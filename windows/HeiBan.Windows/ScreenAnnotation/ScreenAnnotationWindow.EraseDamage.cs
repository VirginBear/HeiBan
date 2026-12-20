using HeiBan.Windows.Engine;
using HeiBan.Windows.Models;
using Microsoft.Graphics.Canvas;
using global::Windows.Foundation;
namespace HeiBan.Windows.ScreenAnnotation;
internal sealed partial class ScreenAnnotationWindow
{
    private void DamageSelectedObjects()
    {
        foreach(var o in _objectDrag?.Selected??_session.SelectedObjects)
        {
            if(o.Extension is "start" or "end" or "both"){_fullDamage=true;continue;}
            var corners=ObjectHandles.Outline(o);if(_objectDrag is { } drag&&drag.IsMoving(o))corners=corners.Select(p=>new InkPoint(p.X+drag.X,p.Y+drag.Y)).ToArray();var pad=Math.Max(40*_dpiScale,o.StrokeWidth+Math.Max(o.ArrowHeadLength??0,(o.ArrowHeadWidth??0)/2));
            // Catmull-Rom curves can extend beyond point bounds; include their control hull after rotation.
            if(o.Type is "stroke" or "pen" or "highlighter" or "paint" or "curve")pad+=Math.Sqrt(o.Width*o.Width+o.Height*o.Height)/3;
            var left=Math.Max(0,Math.Floor(corners.Min(p=>p.X)-pad));var top=Math.Max(0,Math.Floor(corners.Min(p=>p.Y)-pad));
            var right=Math.Min(_overlay.Width,Math.Ceiling(corners.Max(p=>p.X)+pad));var bottom=Math.Min(_overlay.Height,Math.Ceiling(corners.Max(p=>p.Y)+pad));
            if(right<=left||bottom<=top)continue;
            AddScreenDamage(new(left,top,right-left,bottom-top));
        }
    }
    private void DamagePreview()
    {
        if(_preview is null)return;
        if(_preview.Extension is "start" or "end" or "both"){_fullDamage=true;return;}
        var corners=ObjectHandles.Outline(_preview);var pad=_preview.StrokeWidth+40*_dpiScale;
        var left=Math.Max(0,Math.Floor(corners.Min(p=>p.X)-pad));var top=Math.Max(0,Math.Floor(corners.Min(p=>p.Y)-pad));
        var right=Math.Min(_overlay.Width,Math.Ceiling(corners.Max(p=>p.X)+pad));var bottom=Math.Min(_overlay.Height,Math.Ceiling(corners.Max(p=>p.Y)+pad));
        if(right>left&&bottom>top)AddScreenDamage(new(left,top,right-left,bottom-top));
    }
    private Rect? _committedDamage;
    private static bool DamageIntersects(Rect a,Rect b)=>a.Left<b.Right&&b.Left<a.Right&&a.Top<b.Bottom&&b.Top<a.Bottom;
    private void AddScreenDamageIfMoved(Rect? before,Rect? after)
    {
        if(Nullable.Equals(before,after))return;
        AddScreenDamage(before);
        AddScreenDamage(after);
    }
    private void AddScreenDamage(Rect? candidate)
    {
        if(candidate is not { } rectangle)return;
        var left=Math.Max(0,Math.Floor(rectangle.Left));var top=Math.Max(0,Math.Floor(rectangle.Top));
        var right=Math.Min(_overlay.Width,Math.Ceiling(rectangle.Right));var bottom=Math.Min(_overlay.Height,Math.Ceiling(rectangle.Bottom));
        if(right<=left||bottom<=top)return;
        if(_damage is { } old){left=Math.Min(left,old.Left);top=Math.Min(top,old.Top);right=Math.Max(right,old.Right);bottom=Math.Max(bottom,old.Bottom);}
        _damage=new(left,top,right-left,bottom-top);
    }
    private void MarkEraserDamage(VectorMath.RectBounds? bounds,bool full)
    {
        if(full||bounds is null){_dirty=_fullDamage=_committedDirty=true;_committedDamage=null;return;}
        // Screen geometry is physical pixels. Include decoration and antialiasing.
        var b=bounds.Value;var pad=32*_dpiScale;
        var left=Math.Max(0,Math.Floor(b.MinX-pad));var top=Math.Max(0,Math.Floor(b.MinY-pad));
        var right=Math.Min(_overlay.Width,Math.Ceiling(b.MaxX+pad));var bottom=Math.Min(_overlay.Height,Math.Ceiling(b.MaxY+pad));
        if(right<=left||bottom<=top)return;var region=new Rect(left,top,right-left,bottom-top);
        if(!_committedDirty)_committedDamage=region;
        else if(_committedDamage is { } old){left=Math.Min(left,old.Left);top=Math.Min(top,old.Top);_committedDamage=new(left,top,Math.Max(right,old.Right)-left,Math.Max(bottom,old.Bottom)-top);}
        _dirty=_committedDirty=true;AddScreenDamage(region);
    }
    private void RebuildCommitted(EditorSession sceneSession,global::Windows.UI.Color blank)
    {
        if(_objectDrag is null)_renderer.Prune(sceneSession.Document.Objects);
        using var ds=_committed!.CreateDrawingSession();
        Rect? damage=_fullDamage?null:_committedDamage;
        if(damage is {} region)
        {
            // Rasterize antialiased edges in the same device coordinates as a full
            // draw. Translating into a small patch can change rounding by one alpha
            // level. Copy the clear color before clipping so old pixels are replaced.
            ds.Blend=CanvasBlend.Copy;
            ds.FillRectangle(region,blank);
            ds.Blend=CanvasBlend.SourceOver;
        }
        else ds.Clear(blank);
        using var clip=damage is {} area?ds.CreateLayer(1,area):null;
        if(_objectDrag is {} drag)
            (_objectDragRenderer??=new()).Draw(ds,_committed!,_renderer,drag,_viewport,_overlay.Width,_overlay.Height);
        else
            _renderer.RenderObjects(ds,ScreenSceneObjects(sceneSession.DrawingObjects),_viewport,_overlay.Width,_overlay.Height,damage);
        _committedDamage=null;_committedDirty=false;_committedBuilds++;
    }
    private IEnumerable<BoardObject> ScreenSceneObjects(IEnumerable<BoardObject> objects)
        =>_textOriginalId is { } id?objects.Where(item=>item.Id!=id):objects;
}
