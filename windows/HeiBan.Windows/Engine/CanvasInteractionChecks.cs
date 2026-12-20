#if HEIBAN_RELEASE_VALIDATION
using HeiBan.Windows.Diagnostics;
using HeiBan.Windows.Models;
using System.Diagnostics;

namespace HeiBan.Windows.Engine;

// Isolated validation only. No OS input injection, no access to user documents.
// Time the real synchronous tool handlers separately from deferred painting.
internal static class CanvasInteractionChecks
{
    internal static PerformanceMeasurement SwitchTools(Action<string> choose,Func<string> active)
    {
        string[] keys=["pen","highlighter","paint","eraser"];
        var next=0;
        return PerformanceMeasurement.Measure(()=>
        {
            var key=keys[next++%keys.Length];
            choose(key);
            if(active()!=key)throw new InvalidOperationException("Tool did not switch synchronously: "+key);
        });
    }

    internal static async Task<object> EraseAsync()
    {
        var editor=new EditorSession();
        editor.Open(new(){Objects=Enumerable.Range(0,5000).Select(i=>new BoardObject
        {
            Id="fixture-"+i,Type="rect",X=i%100*20,Y=i/100*20,Width=12,Height=12,
            FillColor="#24533D",StrokeColor="#24533D",StrokeWidth=1
        }).ToList()});
        var start=new List<double>();var firstPreview=new List<double>();var commit=new List<double>();
        for(int i=0;i<23;i++)
        {
            var time=Stopwatch.GetTimestamp();
            var gesture=new CircularEraserGesture(editor,5,true);
            var created=Stopwatch.GetElapsedTime(time).TotalMilliseconds;
            gesture.Queue(new(6,i*20+6));
            await gesture.PumpAsync();
            var elapsed=Stopwatch.GetElapsedTime(time).TotalMilliseconds;
            var result=await gesture.CompleteAsync();
            if(result?.Objects.Count!=4999||editor.Document.Objects.Count!=5000)
                throw new InvalidOperationException("Eraser preview isolation or hit count failed");
            var commitStart=Stopwatch.GetTimestamp();
            editor.CommitEraserPreview(result.Objects);
            var committed=Stopwatch.GetElapsedTime(commitStart).TotalMilliseconds;
            editor.Undo();
            if(editor.Document.Objects.Count!=5000)throw new InvalidOperationException("Incomplete erase undo");
            if(i>=3){start.Add(created);firstPreview.Add(elapsed);commit.Add(committed);}
        }
        // Compare multiple batches, an empty contact, a locked item and a
        // diagonal sweep switching to dense work against the full worker.
        editor.Document.Objects[3].IsLocked=true;
        editor.Document.Objects[4].IsVisible=false;
        var paths=new InkPoint[]{new(-50,-50),new(6,6),new(186,6),new(1906,926)};
        var full=new BoardEraserWork(DocumentCodec.Clone(editor.Document),5,true,editor.Document);
        var expected=await Task.Run(()=>full.Apply(paths));
        var sweep=new CircularEraserGesture(editor,5,true);
        foreach(var point in paths){sweep.Queue(point);await sweep.PumpAsync();}
        var actual=await sweep.CompleteAsync();
        if(expected is null||actual is null||!expected.Objects.SequenceEqual(actual.Objects))
            throw new InvalidOperationException("Sparse and full object erase results disagree");
        var cancelled=new CircularEraserGesture(editor,5,true);
        cancelled.Queue(new(6,6));var work=cancelled.PumpAsync();cancelled.Cancel();await work;
        if(await cancelled.CompleteAsync() is not null||editor.Document.Objects.Count!=5000)
            throw new InvalidOperationException("Cancelled eraser changed source");
        start.Sort();firstPreview.Sort();commit.Sort();
        return new{equivalentSweep=true,cancelledSafely=true,samples=start.Count,objects=5000,startP50Ms=start[9],startP95Ms=start[18],firstPreviewP95Ms=firstPreview[18],commitP95Ms=commit[18],
            scope="Circular object eraser from gesture construction through first worker result on UI thread, no presentation"};
    }
}
#endif
