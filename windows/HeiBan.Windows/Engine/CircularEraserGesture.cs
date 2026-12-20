using HeiBan.Windows.Models;
using HeiBan.Windows.Diagnostics;
using System.Diagnostics;
namespace HeiBan.Windows.Engine;

// Queue/preview/complete run on the owning UI thread. Only the isolated worker
// document enters Task.Run; renderers never observe its mutable collections.
internal sealed class CircularEraserGesture
{
    private BoardEraserWork? _worker;
    private SparseObjectContacts? _contacts;
    private readonly double _radius;
    private InkPoint? _previous;
    private bool _changed;
    private List<InkPoint> _pending=[],_processing=[];
    private InkPoint? _lastQueued;
    private long _oldestQueued;
    private readonly long _generation,_epoch;
    private Task? _batch;
    private Task<HeiBanDocument?>? _completion;
    private bool _cancelled;
    internal EditorSession Preview {get;}=new();
    internal VectorMath.RectBounds? Damage {get;private set;}
    internal bool FullDamage {get;private set;}
    internal bool IsFinishing {get;private set;}
    internal event Action? PreviewChanged;
    internal CircularEraserGesture(EditorSession session,double radius,bool whole)
    {
        using var trace=InputLatencyTrace.Measure(InputStage.EraserStart);
        _generation=session.Generation;_epoch=session.DocumentEpoch;
        // The UI preview only reads this starting document. The worker owns the
        // independent clone below; changed previews cross via EraserPreviewPublisher.
        Preview.Open(session.Document);
        _radius=Math.Max(.01,radius);
        if(whole&&session.Document.Objects.Count>=512)_contacts=new(session.Document.Objects);
        else _worker=new(DocumentCodec.Clone(session.Document),_radius,whole,session.Document);
    }
    internal bool Matches(EditorSession session)=>!_cancelled&&session.Generation==_generation&&session.DocumentEpoch==_epoch;
    internal void Queue(InkPoint point)
    {
        if(_cancelled||IsFinishing||(_lastQueued is {} last&&last.X==point.X&&last.Y==point.Y))return;
        if(InputLatencyTrace.Enabled&&_pending.Count==0)_oldestQueued=Stopwatch.GetTimestamp();
        _pending.Add(point);_lastQueued=point;
    }
    internal Task PumpAsync()
    {
        if(_cancelled||IsFinishing||_pending.Count==0||_batch?.IsCompleted==false)return Task.CompletedTask;
        return _batch=DrainAsync();
    }
    private async Task DrainAsync()
    {
        // Start on input, then drain arrivals after each worker completes. A
        // result no longer waits for the next periodic UI timer to be noticed.
        do{await ApplyAsync();}while(!_cancelled&&!IsFinishing&&_pending.Count>0);
    }
    private async Task ApplyAsync()
    {
        // The UI writes only to pending. Drain and completion serialize access to
        // the other buffer until the worker has finished reading every sample.
        var arrival=_oldestQueued;
        (_processing,_pending)=(_pending,_processing);
        if(_contacts is {} contacts)
        {
            var candidates=contacts.Select(_processing,_previous,_radius);
            if(candidates.Count==0){_previous=_processing[^1];_processing.Clear();return;}
            var source=Preview.Document;
            // Dense sweeps use the normal indexed worker for the rest of this drag.
            if(candidates.Count>=512||candidates.Count>source.Objects.Count/2)_contacts=null;
            else source=new HeiBanDocument{SchemaVersion=source.SchemaVersion,Version=source.Version,Board=source.Board,Objects=candidates,ExportedAt=source.ExportedAt,ExtraFields=source.ExtraFields};
            _worker=new(DocumentCodec.Clone(source),_radius,true,source,_previous);
            _previous=_processing[^1];
        }
        var worker=_worker!;
        var snapshot=await Task.Run(()=>worker.Apply(_processing));
        _processing.Clear();
        if(_cancelled||snapshot is null)return;
        if(_contacts is not null)snapshot.Objects=_contacts.Merge(snapshot.Objects);
        _changed=true;Damage=worker.Damage;FullDamage=worker.FullDamage;
        Preview.Open(snapshot);PreviewChanged?.Invoke();
        if(arrival!=0)InputLatencyTrace.Record(InputStage.EraserPreviewWait,Stopwatch.GetElapsedTime(arrival).TotalMilliseconds);
    }
    internal Task<HeiBanDocument?> CompleteAsync()=>_completion??=CompleteCoreAsync();
    private async Task<HeiBanDocument?> CompleteCoreAsync()
    {
        IsFinishing=true;if(_batch is not null)await _batch;
        while(!_cancelled&&_pending.Count>0)await ApplyAsync();
        return !_cancelled&&_changed?Preview.Document:null;
    }
    internal void Cancel(){_cancelled=true;_pending.Clear();_worker?.Cancel();}
}
