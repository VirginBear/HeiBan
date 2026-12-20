using HeiBan.Windows.Diagnostics;
using HeiBan.Windows.Models;

namespace HeiBan.Windows.Engine;

public enum HeldShape { None, Line, Rectangle, Triangle, Circle }

// Keep the original samples alive until release. Both hosts supply screen DIP per
// document unit (the screen overlay stores physical pixels) and a monotonic clock.
public sealed class HeldInk
{
    private InkPoint? _anchor;
    public double Since {get;private set;}
    public HeldShape Shape {get;private set;}
    public IReadOnlyList<InkPoint>? Preview {get;private set;}
    public bool Waiting {get;private set;}

    public void Reset()
    {
        _anchor=null;Preview=null;Waiting=false;Shape=HeldShape.None;
    }

    public bool Move(InkPoint point,double scale,double now)
    {
        if(_anchor is {} a)
        {
            var dx=point.X-a.X;var dy=point.Y-a.Y;
            if((dx*dx+dy*dy)*scale*scale<=144)return false;
        }
        _anchor=point;Since=now;Waiting=true;Preview=null;Shape=HeldShape.None;
        return true;
    }

    public bool TryHold(IReadOnlyList<InkPoint> points,double scale,double now)
    {
        if(!Waiting||now-Since<StraightStrokeRecognizer.HoldSeconds)return false;
        Waiting=false;
        // The last sample may be almost a full movement threshold from the
        // original anchor. Recenter so a single pixel of drift cannot undo a snap.
        if(points.Count>0)_anchor=points[^1];
        using var trace=InputLatencyTrace.Measure(InputStage.HeldRecognition);
        if(!(scale>0)||!double.IsFinite(scale))return false;
        if(StraightStrokeRecognizer.IsEligible(points,scale))
        {
            Shape=HeldShape.Line;Preview=[points[0],points[^1]];return true;
        }
        (Shape,Preview)=ClosedStrokeRecognizer.Fit(points,scale);
        return Preview is not null;
    }
}

internal static class ClosedStrokeRecognizer
{
    private static double Distance(InkPoint a,InkPoint b)
    {
        var x=b.X-a.X;var y=b.Y-a.Y;return Math.Sqrt(x*x+y*y);
    }

    // Fit only single, nearly closed laps. A few linear scans after a hold avoid
    // both a quadratic search for the diameter and per-move geometry work.
    internal static (HeldShape,IReadOnlyList<InkPoint>?) Fit(IReadOnlyList<InkPoint> p,double scale)
    {
        if(p.Count<9)return default;
        double minX=p[0].X,maxX=minX,minY=p[0].Y,maxY=minY,travel=0;
        var previous=p[^1];
        foreach(var point in p)
        {
            minX=Math.Min(minX,point.X);maxX=Math.Max(maxX,point.X);
            minY=Math.Min(minY,point.Y);maxY=Math.Max(maxY,point.Y);
            travel+=Distance(previous,point);previous=point;
        }
        var w=maxX-minX;var h=maxY-minY;var d=Math.Sqrt(w*w+h*h);
        if(!double.IsFinite(d)||Math.Min(w,h)*scale<28||d*scale<50||
            Distance(p[0],p[^1])>d*.16||travel<1.8*d||travel>3.45*d)return default;

        InkPoint At(double x,double y)=>new(x,y){Pressure=p[0].Pressure,TiltX=p[0].TiltX,TiltY=p[0].TiltY};
        var center=At((minX+maxX)/2,(minY+maxY)/2);
        var radius=(w+h)/4;
        if(Math.Abs(w-h)<radius*.32&&Math.Abs(travel-Math.Tau*radius)<radius*.75)
        {
            double error=0,peak=0;var turn=0d;previous=p[^1];
            foreach(var point in p)
            {
                var deviation=Math.Abs(Distance(point,center)-radius);
                error+=deviation*deviation;peak=Math.Max(peak,deviation);
                turn+=(previous.X-center.X)*(point.Y-center.Y)-(previous.Y-center.Y)*(point.X-center.X);
                previous=point;
            }
            if(peak<radius*.18&&error<p.Count*radius*radius*.0064&&Math.Abs(turn)>5.3*radius*radius)
            {
                var ring=new InkPoint[97];
                for(var i=0;i<96;i++)
                {
                    var angle=Math.Tau*i/96;
                    ring[i]=At(center.X+radius*Math.Cos(angle),center.Y+radius*Math.Sin(angle));
                }
                ring[^1]=At(ring[0].X,ring[0].Y);
                return (HeldShape.Circle,ring);
            }
        }

        int Farthest(int start)
        {
            var index=start;var best=0d;
            for(var i=0;i<p.Count;i++)
            {
                var length=Distance(p[i],p[start]);
                if(length>best){index=i;best=length;}
            }
            return index;
        }
        var first=Farthest(0);
        var corners=new List<int>(4){first,Farthest(first)};
        // Split the worst cyclic edge first, including the edge crossing pen-down.
        // Measure against finite segments and reject detours and extra corners.
        while(true)
        {
            corners.Sort();
            double worst=0,perimeter=0,minEdge=d,error=0;
            var split=-1;
            for(var j=0;j<corners.Count;j++)
            {
                var start=corners[j];var end=j+1<corners.Count?corners[j+1]:corners[0]+p.Count;
                var a=p[start];var b=p[end%p.Count];var length=Distance(a,b);
                if(length<.01*d)return default;
                perimeter+=length;minEdge=Math.Min(minEdge,length);
                var dx=(b.X-a.X)/length;var dy=(b.Y-a.Y)/length;
                for(var i=start+1;i<end;i++)
                {
                    var q=p[i%p.Count];var x=q.X-a.X;var y=q.Y-a.Y;
                    var along=Math.Clamp(x*dx+y*dy,0,length);
                    x-=dx*along;y-=dy*along;
                    var squared=x*x+y*y;error+=squared;
                    if(squared>worst){worst=squared;split=i%p.Count;}
                }
            }
            if(worst>d*d*.0049)
            {
                if(corners.Count==4)return default;
                corners.Add(split);continue;
            }
            if(corners.Count<3||minEdge<d*.16||error>p.Count*d*d*.0012||travel>perimeter*1.18)return default;
            break;
        }

        var v=corners.Select(i=>p[i]).ToArray();
        if(v.Length==3)
        {
            var area2=Math.Abs((v[1].X-v[0].X)*(v[2].Y-v[0].Y)-(v[1].Y-v[0].Y)*(v[2].X-v[0].X));
            if(area2<d*d*.16)return default;
        }
        else
        {
            // Average opposite edges to estimate rotation, then project onto an
            // orthogonal basis. Decline skew quadrilaterals rather than flattening them.
            var ux=v[1].X-v[0].X+v[2].X-v[3].X;var uy=v[1].Y-v[0].Y+v[2].Y-v[3].Y;
            var norm=Math.Sqrt(ux*ux+uy*uy);if(norm<.25*d)return default;
            ux/=norm;uy/=norm;
            if(Math.Abs(ux)<.065){ux=0;uy=Math.Sign(uy);}
            if(Math.Abs(uy)<.065){uy=0;ux=Math.Sign(ux);}
            var halfX=norm/4;
            var halfY=((v[3].Y-v[0].Y+v[2].Y-v[1].Y)*ux-(v[3].X-v[0].X+v[2].X-v[1].X)*uy)/4;
            if(Math.Abs(halfY)<.08*d)return default;
            var cx=v.Average(a=>a.X);var cy=v.Average(a=>a.Y);
            for(var i=0;i<4;i++)
            {
                var x=i is 0 or 3?-halfX:halfX;var y=i<2?-halfY:halfY;
                var q=At(cx+ux*x-uy*y,cy+uy*x+ux*y);
                if(Distance(q,v[i])>d*.065)return default;
                v[i]=q;
            }
        }

        // Bound spline overshoot at each vertex without changing the ink format.
        var path=new List<InkPoint>{v[0]};
        for(var i=0;i<v.Length;i++)
        {
            var a=v[i];var b=v[(i+1)%v.Length];
            var steps=(int)Math.Clamp(Math.Ceiling(Distance(a,b)*scale/8),4,256);
            for(var j=1;j<=steps;j++)
            {
                var t=(double)j/steps;
                path.Add(At(a.X+(b.X-a.X)*t,a.Y+(b.Y-a.Y)*t));
            }
        }
        return (v.Length==3?HeldShape.Triangle:HeldShape.Rectangle,path);
    }
}
