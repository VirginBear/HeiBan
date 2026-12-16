using HeiBan.Windows.Diagnostics;
using HeiBan.Windows.Engine;
using HeiBan.Windows.Models;

internal static class CanvasScenarios
{
    public static object Measure()
    {
        // Deterministic, CPU-only operations. Fixture construction is outside the
        // timed section except for resetting the mutable fragment document.
        var points = Enumerable.Range(0, 2048).Select(i => new InkPoint(i, 12 * Math.Sin(i * .35))).ToArray();
        var stroke = new BoardObject { Type = "stroke", Width = 2048, Height = 24, Y = -12 };
        stroke.SetCompletedInkPoints(points);
        var scene = new HeiBanDocument();
        for (var i = 0; i < 5000; i++)
            scene.Objects.Add(new BoardObject { Type = "rect", X = i % 100 * 80, Y = i / 100 * 80,
                Width = 24, Height = 24, ZIndex = i / 2 });
        var index = new EditorSession();
        index.Open(scene);
        index.EnableEraserCandidateIndex();
        var miss = new InkPoint(48, 48);
        var start = new InkPoint(3000, 500);
        var end = new InkPoint(2400, 200);
        var middle = new InkPoint(1024, 0);
        var order = new ObjectOrderCache();
        var editor = new EditorSession();
        long checksum = 0;
        var curve = PerformanceMeasurement.Measure(() => checksum += CurvePreview.Flatten(points).Count);
        var marquee = PerformanceMeasurement.Measure(() =>
        {
            if (WindowSelection.Matches(stroke, start, end)) throw new InvalidOperationException("Unexpected crossing");
        }, 40, 5);
        var eraseMiss = PerformanceMeasurement.Measure(() =>
        {
            if (index.EraseChanged(miss, 4, true)) throw new InvalidOperationException("Unexpected erase");
        }, 40, 100);
        var split = PerformanceMeasurement.Measure(() =>
        {
            editor.Open(new HeiBanDocument { Objects = [stroke] });
            if (!editor.EraseChanged(middle, 18, false) || editor.Document.Objects.Count != 2)
                throw new InvalidOperationException("Expected two surviving fragments");
            checksum += editor.Document.Objects[0].ParsedPoints.Count;
        });
        var orderedRedraw = PerformanceMeasurement.Measure(() =>
        {
            order.Clear();
            checksum += order.Ascending(scene).Count();
        });
        return new { curve, marquee, eraseMiss, split, orderedRedraw, checksum };
    }
}
