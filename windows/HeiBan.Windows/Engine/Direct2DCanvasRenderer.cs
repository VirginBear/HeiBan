using System.Numerics;
using HeiBan.Windows.Models;
using Microsoft.Graphics.Canvas;
using Microsoft.Graphics.Canvas.Brushes;
using Microsoft.Graphics.Canvas.Geometry;
using Microsoft.Graphics.Canvas.Text;
using global::Windows.Foundation;
using global::Windows.Graphics.Imaging;
using global::Windows.UI;

namespace HeiBan.Windows.Engine;

/// <summary>Committed world-space geometry cache. Pointer previews never serialize points to JSON.</summary>
public sealed partial class Direct2DCanvasRenderer : IDisposable
{
    private readonly Dictionary<string, (object Key, CanvasGeometry Geometry)> _geometry = [];
    private readonly Dictionary<string, (CanvasBitmap Bitmap, uint SourceWidth, uint SourceHeight)> _images = [];
    private readonly ObjectViewportCache _viewportCandidates=new();
    // Diagnostic/reference switch; production still falls back automatically for small/dense views.
    internal bool BypassViewportCache { get; set; }
    private readonly List<CanvasGeometry> _liveBlocks=[];
    private long _imageEpoch;
    private InkPoint? _liveFirst;
    private int _liveEnd;
    public void ResetLive()
    {
        foreach(var geometry in _liveBlocks)geometry.Dispose();_liveBlocks.Clear();_liveEnd=0;_liveFirst=null;
        // A released stroke may still need its pixels appended to the scene.
        // Input state can reset immediately without discarding that GPU preview.
        if(_completedWetInk is null){_wetFirst=null;ClearWetTail();}
    }
    public event Action? ResourcesChanged;
    public static Color HexToColor(string? hex, float opacity=1)
    {
        if (string.IsNullOrEmpty(hex) || hex is "none" or "transparent") return Color.FromArgb(0,0,0,0);
        hex=hex.TrimStart('#');
        if (hex.Length==3) hex=string.Concat(hex.Select(c => new string(c,2)));
        if (!uint.TryParse(hex, System.Globalization.NumberStyles.HexNumber, null, out var n)) return Color.FromArgb(255,32,48,40);
        byte alpha = hex.Length==8 ? (byte)n : (byte)255; // Contract colors use #RRGGBBAA.
        if(hex.Length==8) n >>= 8;
        return Color.FromArgb((byte)(alpha*Math.Clamp(opacity,0,1)),(byte)(n>>16),(byte)(n>>8),(byte)n);
    }
    internal static IEnumerable<string> ImageSources(IEnumerable<BoardObject> objects)
        =>objects.Where(o=>o.Type=="image").Select(o=>o.ImageUrl).OfType<string>().Distinct(StringComparer.Ordinal);

    internal void RetainImages(IReadOnlySet<string> sources)
    {
        foreach(var source in _images.Keys.Where(source=>!sources.Contains(source)).ToArray())
        {
            _images[source].Bitmap.Dispose();
            _images.Remove(source);
        }
    }

    public Task LoadImagesAsync(ICanvasResourceCreator device,IEnumerable<BoardObject> objects)
        =>LoadImageSourcesAsync(device,ImageSources(objects).ToArray());

    internal async Task LoadImageSourcesAsync(ICanvasResourceCreator device,IEnumerable<string> sources,Func<bool>? isCurrent=null)
    {
        var epoch=_imageEpoch;var changed=false;
        foreach(var source in sources)
        {
            if(epoch!=_imageEpoch||isCurrent?.Invoke()==false)break;
            if(_images.ContainsKey(source))continue;
            // Local embedded images only. Opening a board never silently downloads remote images.
            if(!source.StartsWith("data:image/",StringComparison.Ordinal))continue;
            try
            {
                var bytes=Convert.FromBase64String(source[(source.IndexOf(',')+1)..]);
                using var stream=new MemoryStream(bytes);
                using var encoded=stream.AsRandomAccessStream();
                var decoder=await BitmapDecoder.CreateAsync(encoded);
                var width=decoder.OrientedPixelWidth;
                var height=decoder.OrientedPixelHeight;
                var target=CanvasImageDecoding.FitTexture(width,height,device.Device.MaximumBitmapSizeInPixels);
                using var pixels=await CanvasImageDecoding.DecodeAsync(decoder,target.Width,target.Height);
                if(epoch!=_imageEpoch||isCurrent?.Invoke()==false)break;
                var bitmap=CanvasBitmap.CreateFromSoftwareBitmap(device,pixels);
                if(epoch!=_imageEpoch||isCurrent?.Invoke()==false){bitmap.Dispose();break;}
                if(_images.TryGetValue(source,out var previous))previous.Bitmap.Dispose();
                _images[source]=(bitmap,width,height);changed=true;
            }
            catch (Exception e) when(e is FormatException or ArgumentException or System.Runtime.InteropServices.COMException)
            {
                Diagnostics.CanvasSurfaceDiagnostics.Record("decode-page-image",e);
            }
        }
        if(changed&&epoch==_imageEpoch&&isCurrent?.Invoke()!=false)ResourcesChanged?.Invoke();
    }
    public void ClearCache()
    {
        _imageEpoch++;ClearCaneShard();ClearRadialResources();ClearLaserResources();ResetLive();ClearWetResources();ClearTextCache();_viewportCandidates.Clear();
        foreach(var value in _geometry.Values)value.Geometry.Dispose(); _geometry.Clear();
        foreach(var value in _images.Values)value.Bitmap.Dispose(); _images.Clear();
    }
    public void Prune(IEnumerable<BoardObject> objects,bool pruneImages=true)
    {
        var all=objects.ToArray();var ids=all.Select(o=>o.Id).ToHashSet();
        if(pruneImages)RetainImages(ImageSources(all).ToHashSet(StringComparer.Ordinal));
        PruneTextCache(ids);
        foreach(var id in _geometry.Keys.Where(id=>!ids.Contains(id)).ToArray()){_geometry[id].Geometry.Dispose();_geometry.Remove(id);}
    }
    public void Dispose()
    {
        ClearCache();
        ClearToolArt();
        _rulerTickText?.Dispose();
        _rulerBadgeText?.Dispose();
        _rulerTickText = _rulerBadgeText = null;
    }
    public void RenderBackground(CanvasDrawingSession ds,BoardMetadata board,ViewportTransform vp,float width,float height)
    {
        var bounded=board.CanvasMode is "fixed" or "notebook";
        ds.Clear(HexToColor(bounded ? "#e9ece6" : board.BackgroundColor));
        var save=ds.Transform; ds.Transform=Matrix3x2.CreateScale((float)vp.Zoom)*Matrix3x2.CreateTranslation((float)vp.X,(float)vp.Y);
        var bounds=bounded ? new Rect(0,0,board.CanvasWidth??595,board.CanvasHeight??842)
            : new Rect(-vp.X/vp.Zoom,-vp.Y/vp.Zoom,width/vp.Zoom,height/vp.Zoom);
        ds.FillRectangle(bounds,HexToColor(board.BackgroundColor));
        using(var clip=ds.CreateLayer(1,bounds))
        {
            var bg=HexToColor(board.BackgroundColor); var dark=(bg.R*0.2126+bg.G*0.7152+bg.B*0.0722)<128;
            var grid=string.IsNullOrEmpty(board.GridColor) ? HexToColor(dark?"#ffffff":"#263f32",.16f) : HexToColor(board.GridColor,.5f);
            double step=board.GridStyle=="staff"?12:32;
            while(step*vp.Zoom<12)step*=2;
            var left=Math.Max(bounds.X,Math.Floor((-vp.X/vp.Zoom)/step)*step);
            var top=Math.Max(bounds.Y,Math.Floor((-vp.Y/vp.Zoom)/step)*step);
            var right=Math.Min(bounds.Right,(width-vp.X)/vp.Zoom); var bottom=Math.Min(bounds.Bottom,(height-vp.Y)/vp.Zoom);
            if(board.GridStyle=="dots")
                for(var x=left;x<right;x+=step)for(var y=top;y<bottom;y+=step)ds.FillCircle((float)x,(float)y,(float)(1/vp.Zoom),grid);
            else if(board.GridStyle is "grid" or "lines" or "staff")
            {
                if(board.GridStyle=="grid")for(var x=left;x<right;x+=step)ds.DrawLine((float)x,(float)top,(float)x,(float)bottom,grid,(float)(1/vp.Zoom));
                for(var y=top;y<bottom;y+=step)
                {if(board.GridStyle=="staff" && ((int)Math.Round(y/step)%8+8)%8>=5)continue;
                    ds.DrawLine((float)left,(float)y,(float)right,(float)y,grid,(float)(1/vp.Zoom));}
            }
        }
        ds.Transform=save;
    }
    public void RenderObjects(CanvasDrawingSession ds,IEnumerable<BoardObject> objects,ViewportTransform vp,float width,float height,
        global::Windows.Foundation.Rect? damage=null)
    {
        // Restrict candidate lookup without shifting the drawing transform.
        var world=new VectorMath.RectBounds(((damage?.Left??0)-vp.X)/vp.Zoom,((damage?.Top??0)-vp.Y)/vp.Zoom,
            ((damage?.Right??width)-vp.X)/vp.Zoom,((damage?.Bottom??height)-vp.Y)/vp.Zoom);
        var old=ds.Transform; var view=Matrix3x2.CreateScale((float)vp.Zoom)*Matrix3x2.CreateTranslation((float)vp.X,(float)vp.Y);
        // Only a fresh session ordered view can share this UI-thread index. Snapshot/export enumerables
        // retain the scan fallback; single previews bypass the index entirely.
        IEnumerable<BoardObject> candidates=objects is OrderedBoardObjects { IsAscending: true } ordered ?
            (BypassViewportCache?ordered:_viewportCandidates.Query(ordered,world)) : objects.OrderBy(o=>o.ZIndex);
        foreach(var o in candidates)
        {
            RenderViewportObject(ds,o,vp,world,view);
        }
        ds.Transform=old;
    }
    internal void RenderOrderedRun(CanvasDrawingSession ds,IReadOnlyList<BoardObject> objects,ViewportTransform vp,float width,float height)
    {
        // Drag runs already retain exact paint order; sorting again per frame adds allocations.
        var world=new VectorMath.RectBounds(-vp.X/vp.Zoom,-vp.Y/vp.Zoom,(width-vp.X)/vp.Zoom,(height-vp.Y)/vp.Zoom);
        var old=ds.Transform;var view=Matrix3x2.CreateScale((float)vp.Zoom)*Matrix3x2.CreateTranslation((float)vp.X,(float)vp.Y);
        foreach(var item in objects)RenderViewportObject(ds,item,vp,world,view);
        ds.Transform=old;
    }
    public void RenderPreview(CanvasDrawingSession ds,BoardObject item,ViewportTransform vp,float width,float height)
    {
        var world=new VectorMath.RectBounds(-vp.X/vp.Zoom,-vp.Y/vp.Zoom,(width-vp.X)/vp.Zoom,(height-vp.Y)/vp.Zoom);
        var old=ds.Transform;var view=Matrix3x2.CreateScale((float)vp.Zoom)*Matrix3x2.CreateTranslation((float)vp.X,(float)vp.Y);
        RenderViewportObject(ds,item,vp,world,view);ds.Transform=old;
    }
    private void RenderViewportObject(CanvasDrawingSession ds,BoardObject o,ViewportTransform vp,VectorMath.RectBounds world,Matrix3x2 view)
    {
            if(o.IsVisible==false)return;
            // Conservative radius handles rotation, stroke padding and sticky decorations.
            var radius=Math.Sqrt(o.Width*o.Width+o.Height*o.Height)/2+o.StrokeWidth+32;
            var cx=o.X+o.Width/2;var cy=o.Y+o.Height/2;
            if(o.Extension is not ("start" or "end" or "both")&&!world.Intersects(new(cx-radius,cy-radius,cx+radius,cy+radius)))return;
            var center=new Vector2((float)cx,(float)cy);
            ds.Transform=Matrix3x2.CreateRotation((float)(o.Rotation*Math.PI/180),center)*view;
            if(o.FlipX||o.FlipY)ds.Transform=Matrix3x2.CreateScale(o.FlipX?-1:1,o.FlipY?-1:1,center)*ds.Transform;
            if(o.PreviewOffsetX!=0||o.PreviewOffsetY!=0)ds.Transform=Matrix3x2.CreateTranslation((float)o.PreviewOffsetX,(float)o.PreviewOffsetY)*ds.Transform;
            RenderObject(ds,o);
    }
    private void RenderObject(CanvasDrawingSession ds,BoardObject o)
    {
        var rect=new Rect(o.X,o.Y,Math.Max(.1,o.Width),Math.Max(.1,o.Height));
        var stroke=HexToColor(o.StrokeColor,(float)o.Opacity);
        var style=StrokeStyle(o.LineStyle);
        if(o.Type=="text")
        {
            ds.FillRectangle(rect,HexToColor(o.FillColor,(float)(o.FillOpacity??o.Opacity)));
            RenderTextBorder(ds,o,rect);
            RenderText(ds,o,rect,stroke);
            return;
        }
        if(o.Type is "stroke" or "pen" or "highlighter" or "paint" or "curve")
        {
            if(o.ParsedPoints.Count==1){var p=o.ParsedPoints[0];ds.FillCircle((float)p.X,(float)p.Y,(float)(o.StrokeWidth/2),stroke);return;}
            var key=o.PointsCacheKey;
            if(!_geometry.TryGetValue(o.Id,out var entry)||!Equals(entry.Key,key))
            {
                entry.Geometry?.Dispose(); var geometry=Path(ds,o.ParsedPoints,false,true);
                if(geometry is null)return;entry=(key,geometry);_geometry[o.Id]=entry;
            }
            ds.DrawGeometry(entry.Geometry,HexToColor(o.StrokeColor,(float)o.Opacity),(float)o.StrokeWidth,style);
            return;
        }
        using ICanvasBrush fill= !string.IsNullOrEmpty(o.FillGradientStart)&&!string.IsNullOrEmpty(o.FillGradientEnd)
            ? new CanvasLinearGradientBrush(ds,HexToColor(o.FillGradientStart,(float)(o.FillOpacity??o.Opacity)),HexToColor(o.FillGradientEnd,(float)(o.FillOpacity??o.Opacity)))
              {StartPoint=new((float)o.X,(float)o.Y),EndPoint=new((float)(o.X+o.Width),(float)(o.Y+o.Height))}
            : new CanvasSolidColorBrush(ds,HexToColor(o.FillColor,(float)(o.FillOpacity??o.Opacity)));
        switch(o.Type)
        {
            case "rect":ds.FillRectangle(rect,fill);ds.DrawRectangle(rect,stroke,(float)o.StrokeWidth,style);break;
            case "circle":
                ds.FillEllipse((float)(o.X+o.Width/2),(float)(o.Y+o.Height/2),(float)(o.Width/2),(float)(o.Height/2),fill);
                ds.DrawEllipse((float)(o.X+o.Width/2),(float)(o.Y+o.Height/2),(float)(o.Width/2),(float)(o.Height/2),stroke,(float)o.StrokeWidth,style);break;
            case "arc":
                var arcR = (float)(o.ArcRadius ?? (o.Width / 2.0));
                var arcCx = (float)(o.X + o.Width / 2.0);
                var arcCy = (float)(o.Y + o.Height / 2.0);
                var arcStart = (float)(o.ArcStartAngle ?? 0.0);
                var arcSweep = (float)(o.ArcSweepAngle ?? 360.0);
                if (Math.Abs(arcSweep) >= 360.0f)
                {
                    if (o.FillColor != "none") ds.FillEllipse(arcCx, arcCy, arcR, arcR, fill);
                    ds.DrawEllipse(arcCx, arcCy, arcR, arcR, stroke, (float)o.StrokeWidth, style);
                }
                else
                {
                    float startRad = arcStart * (float)Math.PI / 180.0f;
                    float sweepRad = arcSweep * (float)Math.PI / 180.0f;
                    float startX = arcCx + arcR * (float)Math.Cos(startRad);
                    float startY = arcCy + arcR * (float)Math.Sin(startRad);
                    using var arcBuilder = new CanvasPathBuilder(ds);
                    arcBuilder.BeginFigure(startX, startY);
                    arcBuilder.AddArc(new Vector2(arcCx, arcCy), arcR, arcR, startRad, sweepRad);
                    arcBuilder.EndFigure(CanvasFigureLoop.Open);
                    using var arcGeom = CanvasGeometry.CreatePath(arcBuilder);
                    ds.DrawGeometry(arcGeom, stroke, (float)o.StrokeWidth, style);
                }
                break;
            case "line": case "arrow":
                if(o is {Type:"arrow",SolidArrow:true})
                {
                    using var arrow=Path(ds,ArrowGeometry.Outline(o),true,false);
                    if(arrow is not null)ds.FillGeometry(arrow,stroke);
                    break;
                }
                var a=new Vector2((float)(o.X1??o.X),(float)(o.Y1??o.Y));var b=new Vector2((float)(o.X2??o.X+o.Width),(float)(o.Y2??o.Y+o.Height));
                var ea=a;var eb=b;if(Vector2.Distance(a,b)>.01f){var direction=Vector2.Normalize(b-a);if(o.Extension is "start" or "both")ea-=direction*100000;if(o.Extension is "end" or "both")eb+=direction*100000;}
                ds.DrawLine(ea,eb,stroke,(float)o.StrokeWidth,style);
                if(o.Type=="arrow" && Vector2.Distance(a,b)>.01f)
                {
                    var d=Vector2.Normalize(b-a);var n=new Vector2(-d.Y,d.X);var len=(float)(o.ArrowHeadLength??16);var w=(float)(o.ArrowHeadWidth??10);
                    // Head length/width stay independent; its continuous outline matches the shaft thickness.
                    ds.DrawLine(b,b-d*len+n*w/2,stroke,(float)o.StrokeWidth);ds.DrawLine(b,b-d*len-n*w/2,stroke,(float)o.StrokeWidth);
                }break;
            case "triangle":case "quadrilateral":case "diamond":case "pentagon":case "star":
                using(var path=Path(ds,Polygon(o),true,false))if(path is not null){ds.FillGeometry(path,fill);ds.DrawGeometry(path,stroke,(float)o.StrokeWidth,style);}break;
            case "tape":
                var tape=HexToColor(o.StrokeColor=="none"?"#F59E0B":o.StrokeColor,(float)(o.Opacity*(o.IsRevealed==true?.12:.96)));
                ds.FillRoundedRectangle(rect,5,5,tape);
                if(o.IsRevealed==true){using var dashed=new CanvasStrokeStyle{DashStyle=CanvasDashStyle.Dash};ds.DrawRoundedRectangle(rect,5,5,stroke,1,dashed);}
                else using(var clipped=ds.CreateLayer(1,rect)){for(var x=o.X-o.Height;x<o.X+o.Width;x+=16)ds.DrawLine((float)x,(float)(o.Y+o.Height),(float)(x+o.Height),(float)o.Y,HexToColor("#FFFFFF",.3f),4);}
                break;
            case "sticky":
                RenderStickyPaper(ds,o,rect);
                RenderTextBorder(ds,o,rect);
                RenderText(ds,o,new Rect(o.X+12,o.Y+12,Math.Max(1,o.Width-24),Math.Max(1,o.Height-24)),stroke);break;
            case "image":
                if(o.ImageUrl is not null && _images.TryGetValue(o.ImageUrl,out var image))
                {
                    var bitmap=image.Bitmap;
                    // Documents keep crop coordinates in source pixels even when this device has a smaller texture.
                    var xScale=bitmap.Size.Width/image.SourceWidth;
                    var yScale=bitmap.Size.Height/image.SourceHeight;
                    var x=Math.Clamp(o.CropX??0,0,image.SourceWidth-1);
                    var y=Math.Clamp(o.CropY??0,0,image.SourceHeight-1);
                    var width=Math.Clamp(o.CropWidth??image.SourceWidth,1,image.SourceWidth-x);
                    var height=Math.Clamp(o.CropHeight??image.SourceHeight,1,image.SourceHeight-y);
                    ds.DrawImage(bitmap,rect,new Rect(x*xScale,y*yScale,width*xScale,height*yScale),(float)o.Opacity);
                }
                else ds.DrawRectangle(rect,HexToColor("#7d9386"),1);break;
            case "pin":DrawPin(ds,new((float)(o.X+o.Width/2),(float)(o.Y+o.Height/2)),1);break;
        }
    }
    public static IReadOnlyList<InkPoint> Polygon(BoardObject o)
    {
        if(o.ParsedPoints.Count>0)return o.ParsedPoints;
        var n=o.Type=="triangle"?3:o.Type=="pentagon"?5:o.Type=="star"?10:4;
        return Enumerable.Range(0,n).Select(i=>{var a=-Math.PI/2+i*Math.PI*2/n;var r=o.Type=="star"&&i%2==1?.45:1;
            return new InkPoint(o.X+o.Width/2+Math.Cos(a)*o.Width/2*r,o.Y+o.Height/2+Math.Sin(a)*o.Height/2*r);}).ToArray();
    }
    private static CanvasGeometry? Path(ICanvasResourceCreator device,IReadOnlyList<InkPoint> pts,bool closed,bool smooth)
    {
        if(pts.Count==0)return null;
        using var b=new CanvasPathBuilder(device);b.BeginFigure((float)pts[0].X,(float)pts[0].Y);
        for(var i=1;i<pts.Count;i++)
        {
            if(!smooth){b.AddLine((float)pts[i].X,(float)pts[i].Y);continue;}
            var p0=pts[Math.Max(0,i-2)];var p1=pts[i-1];var p2=pts[i];var p3=pts[Math.Min(pts.Count-1,i+1)];
            b.AddCubicBezier(new((float)(p1.X+(p2.X-p0.X)/6),(float)(p1.Y+(p2.Y-p0.Y)/6)),
                new((float)(p2.X-(p3.X-p1.X)/6),(float)(p2.Y-(p3.Y-p1.Y)/6)),new((float)p2.X,(float)p2.Y));
        }
        b.EndFigure(closed?CanvasFigureLoop.Closed:CanvasFigureLoop.Open);return CanvasGeometry.CreatePath(b);
    }
    public void RenderPolyline(CanvasDrawingSession ds,IReadOnlyList<InkPoint> points,ViewportTransform vp,string color,double width,double opacity,string lineStyle="solid")
    {
        if(points.Count<2)return;
        var previous=ds.Transform;
        try
        {
            ds.Transform=Matrix3x2.CreateScale((float)vp.Zoom)*Matrix3x2.CreateTranslation((float)vp.X,(float)vp.Y);
            using var geometry=Path(ds,points,false,false);
            if(geometry is not null)ds.DrawGeometry(geometry,HexToColor(color,(float)opacity),(float)width,StrokeStyle(lineStyle));
        }
        finally{ds.Transform=previous;}
    }
    public void RenderLiveStroke(CanvasDrawingSession ds,IReadOnlyList<InkPoint> points,ViewportTransform vp,string color,double width,double opacity,string lineStyle="solid")
    {
        if(points.Count==0)return;
        if(!ReferenceEquals(_liveFirst,points[0]) || points.Count<=_liveEnd){ResetLive();_liveFirst=points[0];}
        // A cubic segment becomes stable once its next sample is present. Cache 64-segment blocks.
        while(points.Count-2-_liveEnd>=64)
        {_liveBlocks.Add(SegmentPath(ds,points,_liveEnd+1,_liveEnd+64));_liveEnd+=64;}
        var old=ds.Transform;ds.Transform=Matrix3x2.CreateScale((float)vp.Zoom)*Matrix3x2.CreateTranslation((float)vp.X,(float)vp.Y);
        var style=StrokeStyle(lineStyle);
        var ink=HexToColor(color,(float)opacity);
        // One opacity layer prevents translucent highlighter blocks accumulating alpha at joins.
        using(var layer=opacity<.99999?ds.CreateLayer((float)opacity):null)
        {
            ink=HexToColor(color);
            foreach(var block in _liveBlocks)ds.DrawGeometry(block,ink,(float)width,style);
            if(points.Count>1){using var tail=SegmentPath(ds,points,_liveEnd+1,points.Count-1);ds.DrawGeometry(tail,ink,(float)width,style);}
            else ds.FillCircle((float)points[0].X,(float)points[0].Y,(float)(width/2),ink);
        }
        ds.Transform=old;
    }
    private static CanvasGeometry SegmentPath(ICanvasResourceCreator device,IReadOnlyList<InkPoint> points,int start,int end)
    {
        using var path=new CanvasPathBuilder(device);var first=points[start-1];path.BeginFigure((float)first.X,(float)first.Y);
        for(var i=start;i<=end;i++)
        {
            var a=points[Math.Max(0,i-2)];var b=points[i-1];var c=points[i];var d=points[Math.Min(points.Count-1,i+1)];
            path.AddCubicBezier(new((float)(b.X+(c.X-a.X)/6),(float)(b.Y+(c.Y-a.Y)/6)),
                new((float)(c.X-(d.X-b.X)/6),(float)(c.Y-(d.Y-b.Y)/6)),new((float)c.X,(float)c.Y));
        }
        path.EndFigure(CanvasFigureLoop.Open);return CanvasGeometry.CreatePath(path);
    }
    public void RenderSelection(CanvasDrawingSession ds,BoardObject? o,ViewportTransform vp,bool handles=true)
    {
        if(o is null)return;
        Vector2 Screen(InkPoint p){var s=vp.WorldToScreen(p.X,p.Y);return new((float)s.X,(float)s.Y);}
        var blue=HexToColor("#328dce");var white=HexToColor("#ffffff");
        if(o.Type is not ("line" or "arrow")||!handles)
        {
            var outline=ObjectHandles.Outline(o).Select(Screen).ToArray();
            for(var i=0;i<4;i++)ds.DrawLine(outline[i],outline[(i+1)%4],blue,1.5f);
        }
        if(!handles)return;
        using var label=new CanvasTextFormat{FontSize=11,FontFamily="Segoe UI"};
        foreach(var handle in ObjectHandles.Get(o,vp.Zoom))
        {
            var p=Screen(handle.Point);
            if(handle.Kind=="rotate")
            {
                ds.DrawLine(Screen(ObjectHandles.Rotate(new(o.X+o.Width/2,o.Y),ObjectHandles.Center(o),o.Rotation)),p,blue,1);
                ds.FillCircle(p,7,white);ds.DrawCircle(p,7,blue,1.5f);
            }
            else if(handle.Kind=="resize")
            {ds.FillRectangle(p.X-4,p.Y-4,8,8,white);ds.DrawRectangle(p.X-4,p.Y-4,8,8,blue,1.5f);}
            else if(handle.Kind is "arc_start" or "arc_end")
            {
                var orange=HexToColor("#f97316");
                ds.FillCircle(p,6,white);ds.DrawCircle(p,6,orange,2f);
                ds.DrawText(handle.Kind=="arc_start"?"起":"訖",p.X+8,p.Y-14,orange,label);
            }
            else
            {
                ds.FillCircle(p,6,white);ds.DrawCircle(p,6,blue,1.5f);
                if(handle.Kind=="endpoint")ds.DrawText(handle.Index==0?"A":"B",p.X+9,p.Y-18,blue,label);
            }
        }
    }
    public void RenderCompass(CanvasDrawingSession ds,CompassToolEngine compass,ViewportTransform vp)
    {
        if(!compass.IsEnabled)return;
        var centerScreen=vp.WorldToScreen(compass.Center.X,compass.Center.Y);
        var cx=(float)centerScreen.X;var cy=(float)centerScreen.Y;
        var radiusScreen=(float)(compass.Radius*vp.Zoom);if(radiusScreen<2)radiusScreen=2;
        var guideColor=HexToColor("#06b6d4",.45f);
        var accentColor=HexToColor("#328dce");
        var orangeColor=HexToColor("#f97316");
        var whiteColor=HexToColor("#ffffff");
        using(var guideStyle=new CanvasStrokeStyle{DashStyle=CanvasDashStyle.Dash})
        {
            ds.DrawEllipse(cx,cy,radiusScreen,radiusScreen,guideColor,1.5f,guideStyle);
        }
        if(compass.IsDrawingArc&&Math.Abs(compass.SweepAngle)>.1)
        {
            var startRad=(float)(compass.StartAngle*Math.PI/180.0);
            var sweepRad=(float)(compass.SweepAngle*Math.PI/180.0);
            var arcStartPx=cx+radiusScreen*(float)Math.Cos(startRad);
            var arcStartPy=cy+radiusScreen*(float)Math.Sin(startRad);
            using var arcBuilder=new CanvasPathBuilder(ds);
            arcBuilder.BeginFigure(arcStartPx,arcStartPy);
            arcBuilder.AddArc(new Vector2(cx,cy),radiusScreen,radiusScreen,startRad,sweepRad);
            arcBuilder.EndFigure(CanvasFigureLoop.Open);
            using var arcGeom=CanvasGeometry.CreatePath(arcBuilder);
            var strokeCol=HexToColor(compass.StrokeColor);
            var strokeW=(float)(compass.StrokeWidth*vp.Zoom);
            using var arcStyle=new CanvasStrokeStyle
            {
                StartCap=CanvasCapStyle.Round,
                EndCap=CanvasCapStyle.Round,
                DashStyle=compass.LineStyle switch{"dashed"=>CanvasDashStyle.Dash,"dotted"=>CanvasDashStyle.Dot,_=>CanvasDashStyle.Solid}
            };
            ds.DrawGeometry(arcGeom,strokeCol,strokeW,arcStyle);
        }
        var rx=cx+radiusScreen*.65f;var ry=cy;
        ds.DrawLine(cx,cy,rx,ry,HexToColor("#06b6d4",.35f),1f);
        ds.FillCircle(rx,ry,9,whiteColor);ds.DrawCircle(rx,ry,9,accentColor,2f);
        using(var textFormat=new CanvasTextFormat{FontSize=10,FontFamily="Segoe UI Variable, Segoe UI",FontWeight=Microsoft.UI.Text.FontWeights.SemiBold})
        {
            var rLabel=$"R: {(int)Math.Round(compass.Radius)} pt";
            ds.DrawText(rLabel,rx+12,ry-7,HexToColor("#243c33"),textFormat);
        }
        var centerFill=compass.IsArmed?orangeColor:whiteColor;
        var centerStroke=compass.IsArmed?orangeColor:accentColor;
        var innerDot=compass.IsArmed?whiteColor:accentColor;
        ds.FillCircle(cx,cy,11,centerFill);ds.DrawCircle(cx,cy,11,centerStroke,2f);ds.FillCircle(cx,cy,3.5f,innerDot);
        var pencilRad=(float)(compass.CurrentPencilAngle*Math.PI/180.0);
        var px=cx+radiusScreen*(float)Math.Cos(pencilRad);var py=cy+radiusScreen*(float)Math.Sin(pencilRad);
        ds.DrawLine(cx,cy,px,py,HexToColor("#f97316",.35f),1f);
        var pencilTipCol=HexToColor(compass.StrokeColor);
        ds.FillCircle(px,py,12,pencilTipCol);ds.DrawCircle(px,py,12,whiteColor,2f);ds.FillCircle(px,py,3.5f,whiteColor);
        var pillText=compass.IsArmed?"● 圓心已鎖定 · 拖筆尖畫弧":"○ 準備階段 · 點圓心鎖定";
        using(var pillFormat=new CanvasTextFormat{FontSize=11,FontFamily="Segoe UI Variable, Segoe UI",FontWeight=Microsoft.UI.Text.FontWeights.Medium})
        {
            var pillBg=compass.IsArmed?HexToColor("#ffedd5",.92f):HexToColor("#f0fdf4",.92f);
            var pillBorder=compass.IsArmed?HexToColor("#f97316"):HexToColor("#22c55e");
            var pillFg=compass.IsArmed?HexToColor("#c2410c"):HexToColor("#15803d");
            var pillRect=new Rect(cx-70,cy+18,140,22);
            ds.FillRoundedRectangle(pillRect,6,6,pillBg);ds.DrawRoundedRectangle(pillRect,6,6,pillBorder,1);
            ds.DrawText(pillText,(float)pillRect.X+6,(float)pillRect.Y+3,pillFg,pillFormat);
        }
    }
    public static void DrawPin(CanvasDrawingSession ds,Vector2 center,float scale,string? color=null)
    {
        var old=ds.Transform;ds.Transform=Matrix3x2.CreateRotation(MathF.PI*35/180)*Matrix3x2.CreateScale(scale)*Matrix3x2.CreateTranslation(center)*old;
        var blue=HexToColor(color??"#39b9dc");var green=HexToColor("#234b43");
        ds.DrawLine(0,8,0,19,HexToColor("#dce8e3"),3);ds.FillEllipse(0,7,10,3,blue);ds.DrawEllipse(0,7,10,3,green,1.2f);
        ds.FillRectangle(-5,-6,10,13,blue);ds.DrawRectangle(-5,-6,10,13,green,1.2f);ds.FillEllipse(0,-6,7,3,blue);ds.DrawEllipse(0,-6,7,3,green,1.2f);ds.Transform=old;
    }
    public void RenderHover(CanvasDrawingSession ds,Vector2 pointer,bool eraser,double diameter,ViewportTransform vp)
    {
        var r=(float)(diameter*vp.Zoom/2);ds.FillCircle(pointer,r,HexToColor(eraser?"#f46e87":"#396a53",.22f));
        ds.DrawCircle(pointer,r,HexToColor(eraser?"#cf4860":"#ffffff"),1.2f);ds.DrawCircle(pointer,r+1,HexToColor("#234b43"),.6f);
    }
}
