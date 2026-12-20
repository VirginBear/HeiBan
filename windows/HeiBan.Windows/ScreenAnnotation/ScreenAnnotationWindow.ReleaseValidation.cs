#if HEIBAN_RELEASE_VALIDATION
using HeiBan.Windows.Engine;
using HeiBan.Windows.Models;
namespace HeiBan.Windows.ScreenAnnotation;
internal sealed partial class ScreenAnnotationWindow
{
    internal async Task<object> ValidateRelease110Async()
    {
        await StartAsync();var assertions=0;var pixelFrames=0;
        void Check(bool condition,string message){assertions++;if(!condition)throw new InvalidOperationException(message);}
        try
        {
            foreach(var dock in new[]{"left","right","bottom","top"}){_chromeDock=dock;RebuildChromeLayout();ResizeChrome();PositionChrome();Check(_chromeTools.Children.Count>0,"Toolbar reparent failed: "+dock);}
            _session.Open(new());_rulerEnabled=true;_rulerCenter=new(600,450);_owner.SetSharedRulerLength(640);_rulerAngle=0;ChooseScreenTool("pen");
            var edgeY = 450 - RulerHeight / 2;
            OnPointer(new("down",500,edgeY));OnPointer(new("move",520,443));OnPointer(new("up",540,edgeY));
            Check(_session.Document.Objects.Single().ParsedPoints.All(p=>Math.Abs(p.Y-edgeY)<.001),"Ruler did not remain latched");
            OnPointer(new("down",500,edgeY-38*RulerScale));OnPointer(new("move",520,437));OnPointer(new("up",540,450));
            Check(_session.Document.Objects.Last().ParsedPoints.Any(p=>Math.Abs(p.Y-437)<.001),"Ruler attracted a stroke begun outside its edge");
            _rulerEnabled=false;CancelGesture();
            var text=await ValidateScreenTextAsync();
            var generationBeforeClear=_session.Generation;
            var dockedSize=AppWindow.Size;
            ShowScreenClearDialog();
            await Task.Delay(150);
            var dialog=_screenClearDialog??throw new InvalidOperationException("Screen clear dialog did not open");
            try
            {
                Check(AppWindow.Size.Width>dockedSize.Width&&AppWindow.Size.Height>dockedSize.Height,"Clear dialog did not expand the screen host");
                Check(dialog.PrimaryButtonText=="全部清除"&&dialog.SecondaryButtonText=="僅清除筆跡"&&dialog.CloseButtonText=="取消","Clear dialog options are incomplete");
            }
            finally{dialog.Hide();}
            for(var i=0;i<30&&_screenClearDialog is not null;i++)await Task.Delay(30);
            Check(_screenClearDialog is null,"Clear dialog did not finish dismissing");
            Check(_session.Generation==generationBeforeClear,"Cancel clear modified the document");
            Check(AppWindow.Size.Width==dockedSize.Width&&AppWindow.Size.Height==dockedSize.Height,
                $"Dismissal did not restore toolbar size from {AppWindow.Size} to {dockedSize}");
            foreach(var brush in new[]{"highlighter","paint"})
            {
                ChooseScreenTool(brush);
                OnPointer(new("down",300,330));
                for(var i=1;i<=6;i++)OnPointer(new("move",300+i*18,330+i%2));
                UpdateScreenHeldInk(_screenHold.Since+StraightStrokeRecognizer.HoldSeconds+.01);
                Check(_screenHold.Shape==HeldShape.Line,"Screen hold did not straighten "+brush);
                OnPointer(new("up",408,330));
                Check(_session.Document.Objects.Last() is {ParsedPoints.Count:2} stroke&&stroke.Type==brush,"Straightened stroke lost its brush type");
            }
            ChooseScreenTool("pen");
            var beforeBox=_session.Document.Objects.Count;
            OnPointer(new("down",240,200));
            for(var i=1;i<=12;i++)OnPointer(new("move",240+i*12,200));
            for(var i=1;i<=10;i++)OnPointer(new("move",384,200+i*10));
            for(var i=1;i<=12;i++)OnPointer(new("move",384-i*12,300));
            for(var i=1;i<=10;i++)OnPointer(new("move",240,300-i*10));
            UpdateScreenHeldInk(_screenHold.Since+.55);
            Check(_screenHold.Shape==HeldShape.Rectangle&&_session.Document.Objects.Count==beforeBox,"Held box preview must not change document");
            Render();OnPointer(new("up",240,200));Render();
            Check(_session.Document.Objects.Count==beforeBox+1&&_session.Document.Objects.Last().Type=="stroke","Box must remain erasable ink");
            _session.Undo();Check(_session.Document.Objects.Count==beforeBox,"One undo must remove one held shape");
            _session.Open(new(){Objects=[new(){Id="erase-me",Type="rect",X=100,Y=100,Width=40,Height=40,FillColor="#5F9E71"},new(){Id="below",Type="rect",X=80,Y=80,Width=100,Height=100,IsLocked=true,StrokeColor="#336699",FillColor="#336699",ZIndex=-1}]});
            ChooseScreenTool("eraser");_eraserWhole=true;_eraserSize=40;Changed();Render();
            OnPointer(new("down",110,110));var gesture=_circularEraser??throw new Exception("No eraser gesture");
            gesture.PreviewChanged+=()=>
            {
                Render();var regional=_target!.GetPixelBytes();_benchmarkFullFrames=true;
                try{Render();Check(regional.AsSpan().SequenceEqual(_target.GetPixelBytes()),"Regional eraser differs from full-frame reference");pixelFrames++;}
                finally{_benchmarkFullFrames=false;}
            };
            OnPointer(new("up",110,110));
            await InsertScreenObjectAsync(new(){Id="inserted",Type="text",Text="2+2=4",X=300,Y=300,Width=100,Height=30},_session.DocumentEpoch);
            Check(_session.Document.Objects.All(o=>o.Id!="erase-me")&&_session.Document.Objects.Any(o=>o.Id=="inserted"),"Completed eraser lost during insertion");
            Check(pixelFrames>0,"No partial erase preview compared");
            _session.Undo();Check(_session.Document.Objects.All(o=>o.Id!="erase-me"&&o.Id!="inserted"),"Insert undo restored an earlier erase");
            _session.Undo();Check(_session.Document.Objects.Any(o=>o.Id=="erase-me"),"Erase undo failed");
            var stale=_session.DocumentEpoch;_session.Open(new());await InsertScreenObjectAsync(new(){Id="late"},stale);Check(_session.Document.Objects.Count==0,"Late edit crossed document epoch");
            ShowScreenCalculatorPanel();Check(IsAuxiliaryToolWindow(_screenCalcWindow!.Handle),"Calculator mistaken for external app");
            ShowScreenTimerPanel();Check(IsAuxiliaryToolWindow(_screenTimerWindow!.Handle),"Timer mistaken for external app");
            ShowScreenCustomizeToolbarWindow();Check(IsAuxiliaryToolWindow(_customizeToolbarWindow!.Handle),"Customize window mistaken for external app");
            _customizeToolbarWindow.Close();_timerCoordinator.TogglePlayPause();EnsureScreenTimerTick();Check(_screenTimerTick!.IsEnabled,"Running timer did not tick");
            CloseFloatingTeachingTools();Check(!_screenTimerTick.IsEnabled&&_timerCoordinator.Status!=TimerStatus.Running,"Screen close left timer running");
            var switchTools=CanvasInteractionChecks.SwitchTools(ChooseScreenTool,()=>_tool);
            Changed();return new{assertions,pixelFrames,text,switchTools,rulerLatch=true,eraserInsertion=true,independentUndo=true,staleEditRejected=true,auxiliaryWindows=true,timerStopped=true};
        }
        finally{await StopAsync();}
    }
}
#endif
