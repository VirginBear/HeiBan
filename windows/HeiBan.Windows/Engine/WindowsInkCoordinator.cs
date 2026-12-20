using HeiBan.Windows.Models;
using Microsoft.UI.Input;
using PointerDeviceType = Microsoft.UI.Input.PointerDeviceType;
namespace HeiBan.Windows.Engine;

/// <summary>Coalesced pointer collector. Uses the UI input thread; this is not InkPresenter.</summary>
public sealed class WindowsInkCoordinator
{
    private readonly List<InkPoint> _points = [];
    private ulong _lastTimestamp;
    private uint _pointer;
    private readonly HeldInk _hold=new();
    private static double Now=>System.Diagnostics.Stopwatch.GetTimestamp()/(double)System.Diagnostics.Stopwatch.Frequency;
    public Func<InkPoint, InkPoint>? Projection { get; set; }
    public bool IsDrawing { get; private set; }
    public ulong LastTimestamp=>_lastTimestamp;
    public bool IsStraight=>_hold.Shape==HeldShape.Line;
    public bool WaitingForHold=>IsDrawing&&Projection is null&&_hold.Waiting;
    public IReadOnlyList<InkPoint> ActiveStrokePoints => _hold.Preview??_points;
    public bool TrySnapHeldInk(double zoom)=>WaitingForHold&&_hold.TryHold(_points,zoom,Now);
    public bool ProcessPointerDown(PointerPoint point, ViewportTransform viewport)
    {
        // Touch draws no ink; reserve it for navigation and ignore palm contacts during pen use.
        if (point.PointerDeviceType == PointerDeviceType.Touch || IsDrawing) return false;
        _pointer = point.PointerId; _lastTimestamp = 0; _points.Clear(); IsDrawing = true;_hold.Reset();
        Append(point, viewport); return true;
    }
    public void ProcessPointerUpdate(IEnumerable<PointerPoint> points, ViewportTransform viewport)
    {
        if (!IsDrawing) return;
        // WinUI batches normally arrive newest first. Walk a monotonic batch
        // backwards without LINQ sorting/temporary arrays on every pointer event.
        if(points is IList<PointerPoint> batch)
        {
            var descending=true;
            for(var i=1;i<batch.Count;i++)if(batch[i].Timestamp>batch[i-1].Timestamp){descending=false;break;}
            if(descending){for(var i=batch.Count-1;i>=0;i--)if(batch[i].PointerId==_pointer)Append(batch[i],viewport);return;}
        }
        // Preserve all samples if an input provider uses a different ordering.
        foreach (var p in points.OrderBy(p => p.Timestamp)) if (p.PointerId == _pointer) Append(p, viewport);
    }
    private void Append(PointerPoint p, ViewportTransform viewport)
    {
        if (_points.Count > 0 && p.Timestamp <= _lastTimestamp) return;
        _lastTimestamp = p.Timestamp;
        var position=p.Position;
        var world=viewport.ScreenToWorld(position.X,position.Y);
        var properties=p.Properties;
        world.Pressure=p.PointerDeviceType==PointerDeviceType.Pen?properties.Pressure:1;
        world.TiltX=properties.XTilt;world.TiltY=properties.YTilt;
        if(Projection is null)_hold.Move(world,viewport.Zoom,Now);
        if (_points.Count > 0 && Math.Abs(world.X-_points[^1].X)+Math.Abs(world.Y-_points[^1].Y)<0.001) return;
        if (Projection is not null) world = Projection(world);
        _points.Add(world);
    }
    public IReadOnlyList<InkPoint> Finish(PointerPoint point, ViewportTransform viewport)
    {
        if (!IsDrawing || point.PointerId != _pointer) return [];
        Append(point, viewport); IsDrawing = false;
        var result = ActiveStrokePoints.ToArray(); _points.Clear(); return result;
    }
    public void Cancel() { IsDrawing = false; _points.Clear();_hold.Reset(); }
}
