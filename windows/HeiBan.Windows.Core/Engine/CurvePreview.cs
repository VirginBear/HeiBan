using HeiBan.Windows.Models;

namespace HeiBan.Windows.Engine;

public static class CurvePreview
{
    private sealed class Cache
    {public object? Key;public IReadOnlyList<InkPoint> Points=[];public VectorMath.RectBounds Bounds;}
    private static readonly System.Runtime.CompilerServices.ConditionalWeakTable<BoardObject,Cache> Geometry=new();
    internal static bool IsCached(BoardObject item)=>Geometry.TryGetValue(item,out var cache)&&
        Equals(cache.Key,item.PointsCacheKey)&&cache.Points.Count!=0;
    public static (IReadOnlyList<InkPoint> Points,VectorMath.RectBounds Bounds) ForObject(BoardObject o)
    {
        var cache=Geometry.GetOrCreateValue(o);
        var points=o.ParsedPoints;var key=o.PointsCacheKey;
        if(!Equals(cache.Key,key)||cache.Points.Count==0)
        {cache.Key=key;cache.Points=Flatten(points);cache.Bounds=VectorMath.ComputeBoundingBox(cache.Points,0);}
        return(cache.Points,cache.Bounds);
    }
    // Identical Catmull-Rom control construction to the Win2D committed curve.
    public static IReadOnlyList<InkPoint> Points(IReadOnlyList<InkPoint> anchors,InkPoint cursor)=>anchors.Concat(new[]{cursor}).ToArray();
    // Temporary control points carry no pressure or document metadata. Only
    // materialize the subdivision endpoints that survive into the hit path.
    private readonly record struct XY(double X,double Y)
    {
        public static XY Mid(XY a,XY b)=>new((a.X+b.X)/2,(a.Y+b.Y)/2);
    }
    public static IReadOnlyList<InkPoint> Flatten(IReadOnlyList<InkPoint> points)
    {
        if(points.Count<2)return points;
        var result=new List<InkPoint>(points.Count){points[0]};
        for(var i=1;i<points.Count;i++)
        {
            var a=points[Math.Max(0,i-2)];var b=points[i-1];var c=points[i];var d=points[Math.Min(points.Count-1,i+1)];
            Subdivide(new(b.X,b.Y),new(b.X+(c.X-a.X)/6,b.Y+(c.Y-a.Y)/6),
                new(c.X-(d.X-b.X)/6,c.Y-(d.Y-b.Y)/6),new(c.X,c.Y),c,0);
        }
        return result;
        void Subdivide(XY a,XY b,XY c,XY d,InkPoint? anchor,int depth)
        {
            var dx=d.X-a.X;var dy=d.Y-a.Y;var len=Math.Sqrt(dx*dx+dy*dy);
            double Offset(XY point)
            {
                var t=len<1e-10?0:Math.Clamp(((point.X-a.X)*dx+(point.Y-a.Y)*dy)/(len*len),0,1);
                var ox=a.X+dx*t-point.X;var oy=a.Y+dy*t-point.Y;
                return Math.Sqrt(ox*ox+oy*oy);
            }
            var flat=Math.Max(Offset(b),Offset(c));
            if(depth>=14||flat<=.04){result.Add(anchor??new InkPoint(d.X,d.Y));return;}
            var ab=XY.Mid(a,b);var bc=XY.Mid(b,c);var cd=XY.Mid(c,d);
            var abc=XY.Mid(ab,bc);var bcd=XY.Mid(bc,cd);var middle=XY.Mid(abc,bcd);
            Subdivide(a,ab,abc,middle,null,depth+1);
            Subdivide(middle,bcd,cd,d,anchor,depth+1);
        }
    }
}
