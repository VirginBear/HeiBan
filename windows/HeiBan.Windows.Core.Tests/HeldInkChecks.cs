using HeiBan.Windows.Engine;
using HeiBan.Windows.Models;
using System.Diagnostics;

static class HeldInkChecks
{
    public static void Run(Action<bool,string> check)
    {
        static List<InkPoint> Edges(params (double X,double Y)[] corners)
        {
            var points=new List<InkPoint>();
            for(int i=1;i<corners.Length;i++)
            {
                var a=corners[i-1];var b=corners[i];
                for(int j=0;j<20;j++)points.Add(new(a.X+(b.X-a.X)*j/20,a.Y+(b.Y-a.Y)*j/20));
            }
            return points;
        }
        var circle=Enumerable.Range(0,80).Select(i=>new InkPoint(65*Math.Cos(i*Math.Tau/80),65*Math.Sin(i*Math.Tau/80))).ToList();
        var box=Edges((0,0),(170,0),(170,100),(0,100),(0,0));
        var triangle=Edges((100,0),(160,140),(0,140),(100,0));
        var line=Edges((0,0),(150,60));
        var times=new List<double>();int positives=0,negatives=0;
        foreach(var scale in new[]{.25,1,2.5})
        foreach(var turn in new[]{0,.42,1.57})
        foreach(var reverse in new[]{true,false})
        foreach(var (source,expected) in new[]{
            (box,HeldShape.Rectangle),(circle,HeldShape.Circle),(triangle,HeldShape.Triangle),(line,HeldShape.Line),
            (line.Where((_,i)=>i%8==0).ToList(),HeldShape.Line),
            (circle.Take(60).ToList(),HeldShape.None),(box.Concat(box).ToList(),HeldShape.None),
            (Edges((0,0),(45,100),(91,0),(135,110),(175,0)),HeldShape.None),
            (Edges((0,0),(180,0),(120,130),(60,130),(0,0)),HeldShape.None),
            (Edges((0,0),(12,0),(12,12),(0,12),(0,0)),HeldShape.None)})
        {
            var angle=turn;var points=new List<InkPoint>();
            for(int i=0;i<source.Count;i++)
            {
                int index=reverse?source.Count-i-1:i;
                if(expected is HeldShape.Rectangle or HeldShape.Triangle or HeldShape.Circle)index=(index+7)%source.Count;
                var q=source[index];
                points.Add(new((q.X*Math.Cos(angle)-q.Y*Math.Sin(angle)+Math.Sin(i*.4))/scale,
                    (q.X*Math.Sin(angle)+q.Y*Math.Cos(angle)+Math.Cos(i*.3))/scale,.8));
            }
            var state=new HeldInk();
            foreach(var p in points)state.Move(p,scale,1);
            check(!state.TryHold(points,scale,1.49),"Do not correct while moving");
            var start=Stopwatch.GetTimestamp();var matched=state.TryHold(points,scale,1.51);
            times.Add(Stopwatch.GetElapsedTime(start).TotalMilliseconds);
            check(matched==(expected!=HeldShape.None)&&state.Shape==expected,
                $"Held ink expected {expected}, got {state.Shape}, scale {scale}, rotation {turn}, reverse {reverse}, points {source.Count}");
            check(!state.Waiting&&!state.TryHold(points,scale,2),"Only one check per hold");
            if(matched)
            {
                positives++;
                var path=state.Preview!;
                check(path[0].Pressure==.8&&path.Count>=2,"Preserve stroke attributes");
                if(expected!=HeldShape.Line)check(Math.Abs(path[0].X-path[^1].X)+Math.Abs(path[0].Y-path[^1].Y)<.001,"Closed path");
                var resting=points[^1];
                state.Move(new(resting.X+1/scale,resting.Y),scale,2);
                check(state.Preview==path,"Small hand tremor should not drop a correction");
                check(state.Move(new(1000/scale,1000/scale),scale,3)&&state.Preview is null&&state.Waiting,"Resume raw ink");
            }
            else negatives++;
        }
        times.Sort();
        Console.WriteLine($"Held ink fixtures {positives} positives, {negatives} negatives. CPU p50 {times[times.Count/2]:F4} ms p95 {times[(int)(times.Count*.95)]:F4} ms (synthetic, includes cold start).");
    }
}
