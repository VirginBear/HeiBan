using static HeiBan.Windows.Localization.Strings;
using System.Diagnostics;
using HeiBan.Windows.Diagnostics;
using System.Text.Json;
using HeiBan.Windows.Engine;
using HeiBan.Windows.Models;
using HeiBan.Windows.Views;
using Microsoft.Graphics.Canvas;
using Microsoft.UI.Windowing;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using global::Windows.Graphics;
using global::Windows.UI;

namespace HeiBan.Windows.ScreenAnnotation;

/// <summary>One independent annotation session over the live desktop; the host board is never its storage.</summary>
internal sealed partial class ScreenAnnotationWindow : Window, IDisposable
{
    private static readonly HashSet<string> ScreenShapeTools=ToolbarUi.ShapeTools.Select(shape=>shape.Key).ToHashSet(StringComparer.Ordinal);
    private readonly MainWindow _owner;
    private readonly NativeOverlayWindow _overlay=new();
    private readonly EditorSession _session=new();
    private readonly Direct2DCanvasRenderer _renderer=new();
    private readonly ViewportTransform _viewport=new();
    private readonly LaserPointerEngine _laser;
    private readonly CaneFeedback _cane=new();
    private void ReportCaneSoundError(string error)=>DispatcherQueue.TryEnqueue(()=>_status.Text=T("藤條音效無法播放：")+error);
    private bool _caneWasAnimating;
    // The screen host reads the same user toolbar file as the board, then applies host filtering without rewriting that preference.
    private ToolbarPreferences _toolbarPreferences;
    private nint _lastExternal;
    private double _dpiScale=1;
    private FileStream? _sessionLease;
    private readonly string _recoveryPath;
    private readonly Func<Task> _requestStart;
    private readonly DispatcherTimer _renderTimer=new(){Interval=TimeSpan.FromMilliseconds(16)};
    // Focus restoration does not need frame-rate polling; keep this outside the drawing tick.
    private readonly DispatcherTimer _focusRememberTimer=new(){Interval=TimeSpan.FromMilliseconds(250)};
    // Poll only during an active pen gesture; idle rendering never pays for straight-line recognition.
    private readonly DispatcherTimer _straightenTimer=new(){Interval=TimeSpan.FromMilliseconds(100)};
    private readonly DispatcherTimer _saveTimer=new(){Interval=TimeSpan.FromSeconds(1)};
    private readonly TextBlock _status=new(){FontSize=11,Text=T("螢幕畫布"),TextTrimming=TextTrimming.CharacterEllipsis,VerticalAlignment=VerticalAlignment.Center};
    private readonly Button _mode=new(){Content=T("操作穿透")};
    private readonly Dictionary<string,Button> _buttons=[];
    private CanvasRenderTarget? _target,_committed;
    private bool _committedDirty=true,_fullDamage=true,_benchmarkFullFrames;
    private global::Windows.Foundation.Rect? _damage,_lastLaserDamage,_lastCaneDamage;
    private InkPoint? _lastLaserTip;
    private long _presentedBytes,_renderedFrames,_committedBuilds;
    private BoardObject? _preview,_manipulation;
    private ObjectHandles.Handle? _handle;
    private string? _selectionClickId;
    private readonly List<InkPoint> _points=[];
    private InkPoint? _start,_last;
    private readonly HeldInk _screenHold=new();
    private string _screenExtension="none";
    private bool _radialInitialized;
    private string _toolValue="pen";
    private string _tool{get=>_toolValue;set{var previous=_toolValue;_toolValue=value;if(_radialInitialized&&previous!=value)TrackRadialTool(value);}}
    private string _color="#EF4444",_dash="solid",_fill="none";
    private readonly List<InkPoint> _curveAnchors=[];
    private double _width=4,_opacity=1,_eraserSize=24;
    private bool _eraserWhole=true,_marquee;
    private string[] _marqueeSelection=[];
    private bool _drawing=true,_dirty,_stopping,_disposed;
    private readonly SemaphoreSlim _saveGate=new(1,1);
    private CancellationTokenSource? _captureCancellation;
    public bool IsActive {get;private set;}
    public ScreenAnnotationWindow(MainWindow owner,string dataDirectory,Func<Task> requestStart,LaserPointerEngine laser)
    {
        _owner=owner;_requestStart=requestStart;_laser=laser;_toolbarPreferences=ToolbarPreferencesStore.Load(dataDirectory);
        _recoveryPath=Path.Combine(dataDirectory,"ScreenAnnotations","session.heiban");
        Title=T("我的螢幕就是我的畫布");
        InitializeChrome();InitializeScreenRadial();
        if(AppWindow.Presenter is OverlappedPresenter presenter){presenter.PreferredMinimumWidth=1;presenter.PreferredMinimumHeight=1;presenter.IsAlwaysOnTop=true;presenter.IsResizable=false;presenter.SetBorderAndTitleBar(false,false);}
        _dpiScale=NativeOverlayWindow.DpiScale(WinRT.Interop.WindowNative.GetWindowHandle(this));ResizeChrome();
        AppWindow.Closing+=async(_,e)=>{if(_disposed)return;e.Cancel=true;if(_screenClearDialog is { } dialog){dialog.Hide();return;}await StopAsync();};
        _overlay.Pointer+=OnPointer;_overlay.BoundsChanged+=async()=>{if(IsActive&&!_stopping){if(_circularEraser?.IsFinishing==true)await CompleteCircularEraserAsync();if(!IsActive||_stopping)return;CancelGesture();CreateTarget();Changed();ResizeChrome();PositionChrome();}};
        _overlay.Failed+=e=>{SetDrawing(false);_status.Text=T("繪圖未完成：")+e.Message;};
        _overlay.Hotkey+=async id=>
        {
            if(_stopping)return;
            if(id==1){await _requestStart();return;}
            if(!IsActive||_captureCancellation is not null||_screenClearDialog is not null)return;
            if(id==2)SetDrawing(!_drawing);else if(id==3)await CaptureAsync();else if(id==4)await StopAsync();else if(id==5)ShowScreenClearDialog();
        };
        var failed=0;
        foreach(var key in new[]{(1,0x41u),(2,0x44u),(3,0x53u),(4,0x51u),(5,0x4Bu)})if(!_overlay.RegisterShortcut(key.Item1,0x0002|0x0001,key.Item2))failed++;
        _hotkeyRegistrationFailed=failed>0;if(failed>0)_status.Text=T("部分快捷鍵被其他程式占用，請使用控制列按鈕。");
        _renderTimer.Tick+=(_,_)=>{if(!IsActive)return;try{PollScreenRadial();RefreshScreenShiftPreview();while(_cane.TakeImpactSound(Now) is >0 and var impact)CaneSound.PlayImpact(impact,ReportCaneSoundError);UpdateScreenEraser();UpdateScreenMagnetHover();if(_dirty||_laser.Samples.Count>0||_cane.NeedsAnimation(Now)||_caneWasAnimating)Render();}catch(Exception e){_renderTimer.Stop();_overlay.Hide();CloseCaptureOutput();_status.Text=T("螢幕繪圖已停止：")+e.Message;}};
        _focusRememberTimer.Tick+=(_,_)=>{if(IsActive)RememberExternalFocus();};
        _straightenTimer.Tick+=(_,_)=>UpdateScreenHeldInk(Now);
        _saveTimer.Tick+=async(_,_)=>{_saveTimer.Stop();if(!_owner.AutoSaveEnabled||_stopping||!IsActive)return;if(_start is not null||_textDraft is not null||_session.HasTransaction){_saveTimer.Start();return;}await SaveAsync();};
        AppWindow.Hide();
    }
    public async Task StartAsync()
    {
        if(IsActive){AppWindow.Show();Activate();return;}
        _toolbarPreferences=ToolbarPreferencesStore.Load(Path.GetDirectoryName(Path.GetDirectoryName(_recoveryPath))!);RebuildChromeLayout();
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(_recoveryPath)!);_sessionLease=new FileStream(_recoveryPath+".lock",FileMode.OpenOrCreate,FileAccess.ReadWrite,FileShare.None);
            var doc=File.Exists(_recoveryPath)?DocumentCodec.Decode(await File.ReadAllTextAsync(_recoveryPath)):new HeiBanDocument{Board=new BoardMetadata{Title=T("螢幕註記"),CanvasMode="fixed",BackgroundColor="transparent",GridStyle="blank"}};
            _session.Open(doc);_renderer.ClearCache();CreateTarget();await _renderer.LoadCaneArtAsync(_target!);await _renderer.LoadImagesAsync(_target!,doc.Objects);
            IsActive=true;_laser.Clear();_owner.CloseRadialSettings();_owner.AppWindow.Hide();RememberExternalFocus();SetDrawing(true);Render();_overlay.Show(true);
            ResizeChrome();RefreshButtons();
            PositionChrome();AppWindow.Show();Activate();_renderTimer.Start();_focusRememberTimer.Start();
        }
        catch(Exception e){_sessionLease?.Dispose();_sessionLease=null;IsActive=false;CloseCaptureOutput();_overlay.Hide();AppWindow.Hide();_owner.AppWindow.Show();_owner.Activate();throw new InvalidOperationException("無法開啟螢幕畫布："+e.Message,e);}
    }
    private void CreateTarget()
    {
        _captureOutput?.Present(null);
        _committedDamage=null;_target?.Dispose();_committed?.Dispose();_target=new CanvasRenderTarget(CanvasDevice.GetSharedDevice(),_overlay.Width,_overlay.Height,96);
        _committed=new CanvasRenderTarget(CanvasDevice.GetSharedDevice(),_overlay.Width,_overlay.Height,96);_committedDirty=_fullDamage=true;_damage=null;
        var board=_session.Document.Board;board.ExtraFields??=[];
        var oldX=board.ExtraFields.TryGetValue("windowsScreenOriginX",out var x)&&x.TryGetInt32(out var xx)?xx:_overlay.Left;
        var oldY=board.ExtraFields.TryGetValue("windowsScreenOriginY",out var y)&&y.TryGetInt32(out var yy)?yy:_overlay.Top;
        if(oldX!=_overlay.Left||oldY!=_overlay.Top)foreach(var o in _session.Document.Objects)_session.Move(o,oldX-_overlay.Left,oldY-_overlay.Top);
        board.ExtraFields["windowsScreenOriginX"]=JsonSerializer.SerializeToElement(_overlay.Left);board.ExtraFields["windowsScreenOriginY"]=JsonSerializer.SerializeToElement(_overlay.Top);
        _session.Document.Board.CanvasWidth=_overlay.Width;_session.Document.Board.CanvasHeight=_overlay.Height;
    }
    private bool _hotkeyRegistrationFailed;
    private async void SetDrawing(bool value)
    {
        if(_circularEraser?.IsFinishing==true)await CompleteCircularEraserAsync();
        RememberExternalFocus();
        FinishScreenText();CancelGesture();_drawing=value;_overlay.SetDrawing(value);_overlay.SetManipulationCursor(null,null,_tool,_tool=="laser"?_laser.Color:_color);UpdateScreenEraser();
        _status.Text=value?T("作畫中 · 右鍵物件可編輯"):T("操作中 · Ctrl+Alt+D 繼續作畫");
        RefreshMode();ResizeChrome();PositionChrome();
        _laser.Clear();_dirty=_fullDamage=_committedDirty=true;if(value)FocusScreenChrome();else NativeOverlayWindow.RestoreFocus(_lastExternal);SyncOperateRadial();
    }
    private void RememberExternalFocus()
    {var current=NativeOverlayWindow.CurrentForeground;if(current!=0&&current!=_overlay.Handle&&current!=WinRT.Interop.WindowNative.GetWindowHandle(this)&&current!=WinRT.Interop.WindowNative.GetWindowHandle(_owner)&&current!=(_radialSettings?.Handle??0)&&!IsAuxiliaryToolWindow(current))_lastExternal=current;}
    private void RefreshButtons()
    {
        foreach(var pair in _buttons)
        {
            var active=pair.Key==_tool||(pair.Key=="magnet"&&_toolbarPreferences.MagnetEnabled)||(pair.Key=="ruler"&&_rulerEnabled)||(pair.Key=="compass"&&_compass.IsEnabled)||(pair.Key=="shapes"&&ScreenShapeTools.Contains(_tool));
            var tint=Microsoft.UI.ColorHelper.FromArgb(active?(byte)70:(byte)0,116,156,141);
            if(pair.Value.Background is not SolidColorBrush brush||brush.Color!=tint)pair.Value.Background=new SolidColorBrush(tint);
        }
        RefreshScreenStyleButtons();
        foreach(var pair in _buttons)
        {
            ToolbarUi.LabelMode(pair.Value,pair.Key,_toolbarPreferences.DisplayMode=="labels",32,VerticalChrome,ToolbarUi.SizeScale(_toolbarPreferences.ToolbarSize));
        }
    }
    private long _lastRenderTimestamp,_pendingInkArrival;
    private static readonly long MinImmediateFrameTicks=(long)(Stopwatch.Frequency/120.0);
    internal void PresentScreenImmediate(bool force=false)
    {
        if(!IsActive||_stopping||!_dirty||!_renderTimer.IsEnabled)return;
        var now=Stopwatch.GetTimestamp();
        if(!force&&_lastRenderTimestamp!=0&&(now-_lastRenderTimestamp)<MinImmediateFrameTicks)return;
        Render();
    }
    private void OnPointer(NativeOverlayWindow.PointerEvent input)
    {
        // Match the main canvas trace to the most recent input represented by a
        // submitted frame. Synthetic validation events do not count as human input.
        if(InputLatencyTrace.Enabled&&input.Live&&_drawing&&_start is not null&&
            input.Kind=="move"&&_tool is "pen" or "paint" or "highlighter")
            _pendingInkArrival=Stopwatch.GetTimestamp();
        OnPointerCore(input);
        if(input.Live&&_dirty)PresentScreenImmediate(input.Kind is "down" or "up" or "rightup");
    }
    private void OnPointerCore(NativeOverlayWindow.PointerEvent input)
    {
        if(!IsActive||_stopping||_captureCancellation is not null||_screenClearDialog is not null)return;
        if(input.Kind=="cancel"){if(_radialGesture.Holding)CancelRadial();else CancelGesture();return;}
        if(!_drawing)return;
        if(input.Kind is "down" or "double" or "rightdown"&&_chromeFlyout is not null)
        {
            CommitScreenStyle();
            _chromeFlyout.Hide();
            _chromeFlyout=null;
        }
        if(input.Kind=="leave"){if(_cane.Point is not null){_cane.Clear();_dirty=true;}return;}
        var p=new InkPoint(input.X,input.Y,1);
        if(HandleRadialInput(input,p))return;
        if(HandleObjectDrag(input,p))return;
        // Like the laser, the cane owns clicks before object hit tests; holding
        // or moving never repeats its sound or creates document objects.
        if(_tool=="cane")
        {
            UpdateScreenShapeCursor(p);
            if(_cane.Move(p))_dirty=true;
            if(input.Kind is "down" or "double"&&input.LeftDown){_cane.Strike(p,Now,new(p.X/_dpiScale,p.Y/_dpiScale));CaneSound.PlaySwing(ReportCaneSoundError);_dirty=true;}
            return;
        }
        // Laser owns this whole input route: hover/right/double never reach object hit tests.
        if(_tool=="laser")
        {
            UpdateScreenShapeCursor(p);
            if(input.Kind is "down" or "double"&&input.LeftDown){_laser.Press(p,Now);_dirty=true;}
            else if(input.Kind=="move"&&input.LeftDown){_laser.MovePressed(p,Now);if(_laser.IsPressed)_dirty=true;}
            else if(_laser.IsPressed){_laser.Release();_dirty=true;}
            return;
        }
        var vp=new System.Numerics.Vector2((float)p.X,(float)p.Y);
        if(input.Kind=="double"&&_tool!="select")input=input with{Kind="down"};
        if(_rulerEnabled)
        {
            if(input.Kind=="down"&&!input.RightDown)
            {
                if(RulerAngleHit(vp)){ShowScreenRulerSettings(_buttons.TryGetValue("ruler",out var rb)?rb:_moreButton,new global::Windows.Foundation.Point(p.X,p.Y));return;}
                if(RulerPivotHit(vp)){_rulerPivotMoving=true;DamageRuler();_dirty=true;return;}
                if(RulerLeftEdgeHit(vp)){BeginRulerStretch(vp,-1);return;}
                if(RulerRightEdgeHit(vp)){BeginRulerStretch(vp,1);return;}
                if(RulerRotationHit(vp)){BeginRulerRotation(vp);DamageRuler();_dirty=true;return;}
                if(RulerHit(vp)){_rulerMoving=true;_last=p;DamageRuler();_dirty=true;return;}
            }
            else if(input.Kind=="move")
            {
                if (_rulerStretchSide != 0)
                {
                    StretchRuler(vp);
                    _overlay.SetRulerCursor("resize");
                    return;
                }
                if(_rulerMoving&&_last is not null)
                {
                    var delta=vp-new System.Numerics.Vector2((float)_last.X,(float)_last.Y);
                    _rulerCenter+=delta;_last=p;
                    _overlay.SetRulerCursor("move");
                    DamageRuler();_dirty=true;return;
                }
                if(_rulerRotating)
                {
                    RotateRuler(vp);
                    _overlay.SetRulerCursor("rotate");
                    DamageRuler();_dirty=true;return;
                }
                if(_rulerPivotMoving){MoveRulerPivot(vp);DamageRuler();_dirty=true;return;}

                if(!input.LeftDown&&!input.RightDown)
                {
                    if(RulerLeftEdgeHit(vp)||RulerRightEdgeHit(vp))_overlay.SetRulerCursor("resize");
                    else if(RulerRotationHit(vp))_overlay.SetRulerCursor("rotate");
                    else if(RulerHit(vp))_overlay.SetRulerCursor("move");
                    else _overlay.SetRulerCursor(null);
                }
            }
            else if(input.Kind=="up"&&(_rulerMoving||_rulerRotating||_rulerPivotMoving||_rulerStretchSide!=0))
            {
                if (_rulerStretchSide != 0) StretchRuler(vp);
                FinishRulerStretch();
                _rulerMoving=_rulerRotating=_rulerPivotMoving=false;_last=null;DamageRuler();_dirty=true;return;
            }
            if(_tool is "pen" or "highlighter" or "paint")
            {
                if(input.Kind=="down")LatchRuler(vp);
                if(input.Kind=="down"||_start is not null&&input.Kind is "move" or "up")p=ProjectOnRuler(p);
            }
        }
        if(_compass.IsEnabled)
        {
            if(input.Kind=="down"&&!input.RightDown)
            {
                if(CompassCenterHit(vp)){_compassCenterMoving=true;_compassCenterMoved=false;DamageCompass();_dirty=true;return;}
                if(CompassRadiusHit(vp)){_compassRadiusMoving=true;DamageCompass();_dirty=true;return;}
                if(CompassPencilHit(vp)){_compassPencilMoving=true;DamageCompass();_dirty=true;return;}
            }
            else if(input.Kind=="move"&&(_compassCenterMoving||_compassRadiusMoving||_compassPencilMoving))
            {
                if(_compassCenterMoving){_compass.MoveCenter(p);_compassCenterMoved=true;DamageCompass();_dirty=true;return;}
                if(_compassRadiusMoving){var dist=Math.Sqrt(Math.Pow(p.X-_compass.Center.X,2)+Math.Pow(p.Y-_compass.Center.Y,2));_compass.AdjustRadius(dist/.65);DamageCompass();_dirty=true;return;}
                if(_compassPencilMoving)
                {
                    var angleRad=Math.Atan2(p.Y-_compass.Center.Y,p.X-_compass.Center.X);
                    var angleDeg=angleRad*180.0/Math.PI;if(angleDeg<0)angleDeg+=360.0;
                    if(!_compass.IsArmed)_compass.PositionPencil(angleDeg);
                    else{if(!_compass.IsDrawingArc)_compass.StartArc(angleDeg);else _compass.UpdateSweep(angleDeg);}
                    DamageCompass();_dirty=true;return;
                }
            }
            else if(input.Kind=="up"&&(_compassCenterMoving||_compassRadiusMoving||_compassPencilMoving))
            {
                if(_compassCenterMoving){if(!_compassCenterMoved)_compass.ToggleArmed();_compassCenterMoving=_compassCenterMoved=false;DamageCompass();_dirty=true;return;}
                if(_compassRadiusMoving){_compassRadiusMoving=false;DamageCompass();_dirty=true;return;}
                if(_compassPencilMoving)
                {
                    if(_compass.IsDrawingArc)
                    {
                        _compass.FinishArcDrawing();
                        if(Math.Abs(_compass.SweepAngle)>=.5)
                        {
                            _compass.StrokeColor=_color;
                            _compass.StrokeWidth=_width*_dpiScale;
                            _compass.LineStyle=_dash;
                            var arcObj=_compass.CreateArcObject("screen","screen_page",fullCircle:false);
                            _session.Begin();_session.Add(arcObj);_session.SelectedId=arcObj.Id;_session.Commit();
                            _compass.Prepare();
                            _tool="select";
                            _overlay.SetManipulationCursor(null,null,_tool,_tool=="laser"?_laser.Color:_color);
                            RefreshButtons();Changed();
                        }
                        else _compass.SweepAngle=0;
                    }
                    _compassPencilMoving=false;DamageCompass();_dirty=true;return;
                }
            }
        }
        if(HandleCircularEraser(input,p))return;
        if(input.Kind=="down"&&_tool is "pen" or "highlighter" or "paint")
        {_screenMagnetIndex=null;_screenMagnetTarget=null;} // No snap lookup or stale reference index during freehand ink.
        if(IsMagnetDrawingTool(_tool))
        {
            _constructionPointer=new(p.X,p.Y,p.Pressure);_constructionShift=input.Shift;
            EnsureScreenMagnetIndex();
            if(!input.Shift&&_toolbarPreferences.MagnetEnabled&&_screenMagnetIndex is not null)p=_screenMagnetIndex.Snap(p,out _);
            else if(input.Shift)_screenMagnetTarget=null;
        }
        UpdateScreenShapeCursor(p);
        if(input.Kind=="move"&&_start is null&&_tool=="eraser"){UpdateScreenEraser();return;}
        if(input.Kind=="right"){FinishScreenText();ScreenRightClick(p);return;}
        if(input.Kind=="double")
        {
            FinishScreenText();var hit=_session.HitSelection(p,6);
            if(hit is {IsLocked:not true,Type:"tape"}){_session.Begin();hit.IsRevealed=hit.IsRevealed!=true;_session.Commit();Changed();}
            else if(hit is {IsLocked:not true,Type:"text" or "sticky"})BeginScreenText(p,hit);
            else if(hit is {IsLocked:not true}){CancelGesture();_tool="select";_session.SelectedId=hit.Id;RefreshButtons();Changed();ShowBrushSettings();}
            return;
        }
        if(input.Kind=="down"){if(_chromeFlyout is not null){CommitScreenStyle();_chromeFlyout.Hide();_chromeFlyout=null;}if(_textInput is not null){FinishScreenText();return;}if(_tool is "text" or "sticky")
            {
                var existing=_session.HitSelection(p,0);
                if(existing is {IsLocked:not true}&&existing.Type==_tool)BeginScreenText(p,existing);
                else BeginScreenText(p,type:_tool);
                return;
            }}
        if(_preview is not null)DamagePreview();
        var regularPolygon=ShapeConstruction.IsVertexPolygon(_tool)&&input.Shift&&_curveAnchors.Count<=1;
        if(regularPolygon&&input.Kind=="move"&&input.LeftDown&&_curveAnchors.Count==1&&_start is null)
        {_start=_last=_curveAnchors[0];_curveAnchors.Clear();_preview=Styled(new BoardObject{Type=_tool});}
        if((_tool is "curve" or "triangle" or "quadrilateral")&&!regularPolygon&&_start is null)
        {
            if(input.Kind=="down")_curveAnchors.Add(p);
            if(_curveAnchors.Count==0)return;
            _preview??=new BoardObject{Type=_tool};Styled(_preview);
            var needed=_tool=="quadrilateral"?4:3;
            var points=_curveAnchors.Count==needed?_curveAnchors.ToArray():_tool=="curve"?CurvePreview.Points(_curveAnchors,p):_curveAnchors.Concat(new[]{p}).ToArray();
            var bounds=VectorMath.ComputeBoundingBox(_tool=="curve"?CurvePreview.Flatten(points):points,_width*_dpiScale);
            _preview.X=bounds.MinX;_preview.Y=bounds.MinY;_preview.Width=bounds.Width;_preview.Height=bounds.Height;_preview.SetCompletedInkPoints(points);
            if(_curveAnchors.Count==needed){_session.AppendShape(_preview);_preview=null;_curveAnchors.Clear();Changed();}
            DamagePreview();_dirty=true;return;
        }
        if(_tool=="lasso")
        {
            if(input.Kind=="down")
            {
                DamageSelectedObjects();_start=_last=p;_points.Clear();_points.Add(p);
                _marqueeSelection=input.Shift?_session.SelectedIds.ToArray():[];
                if(!input.Shift)_session.SelectedId=null;
                _dirty=_fullDamage=true;return;
            }
            if(_start is null||input.Kind is not("move" or "up"))return;
            if(_last is not null&&Math.Pow(p.X-_last.X,2)+Math.Pow(p.Y-_last.Y,2)>=4)_points.Add(p);
            _last=p;
            if(input.Kind=="up")
            {
                DamageSelectedObjects();
                if(_points.Count>=3)_session.SetSelection(_session.VisibleObjects.Where(o=>LassoSelection.Intersects(o,_points)).Select(o=>o.Id).Concat(_marqueeSelection));
                _points.Clear();_start=_last=null;_marqueeSelection=[];
                _tool="select";
                _overlay.SetManipulationCursor(null,null,_tool,_tool=="laser"?_laser.Color:_color);
                RefreshButtons();
                RefreshScreenStyleButtons();
                Changed();
                if(_session.Selected is not null)FocusScreenChrome();
            }
            else _dirty=true;
            return;
        }
        if(_selectionClickId is { } clicked&&_start is not null&&input.Kind is "move" or "up")
        {
            var click=Math.Abs(p.X-_start.X)<3*_dpiScale&&Math.Abs(p.Y-_start.Y)<3*_dpiScale;
            if(click&&input.Kind=="move")return;
            if(click){DamageSelectedObjects();_session.Commit();_session.SelectedId=clicked;ClearObjectDrag();_selectionClickId=null;_start=_last=null;_points.Clear();_manipulation=null;RefreshScreenStyleButtons();_dirty=_fullDamage=true;FocusScreenChrome();return;}
            _selectionClickId=null;
        }
        if(input.Kind=="move"&&_last is not null&&p.X==_last.X&&p.Y==_last.Y)return;
        var regionalSelection=input.Kind is "move" or "up"&&_start is not null&&_tool=="select"&&!_marquee;
        if(regionalSelection)DamageSelectedObjects();
        if(input.Kind is "move" or "up"&&_start is null)return; // Hovering with a normal tool changes no pixels.
        if(input.Kind=="down")
        {
            if(_tool=="select")DamageSelectedObjects(); // Remove the previous selection adorners even when the new gesture starts on blank space.
            _start=_last=p;if(regularPolygon&&_curveAnchors.Count==1){_start=_curveAnchors[0];_curveAnchors.Clear();}if(_tool is not("select" or "pen" or "highlighter" or "paint")&&!ScreenShapeTools.Contains(_tool)&&_tool!="tape")_session.Begin();_points.Clear();_points.Add(p);
            _screenHold.Reset();_straightenTimer.Stop();
            if(_tool is "pen" or "highlighter" or "paint"&&_snapEdge is null)
            {
                _screenHold.Move(p,1/_dpiScale,Now);_straightenTimer.Start();
            }
            if(_tool=="select")
            {
                var additive=input.Control||input.Shift;
                var hit=_session.HitSelection(p,6);
                _handle=!additive&&_session.SelectedIds.Count==1&&_session.Selected is {IsLocked:not true} selected&&(hit is null||hit.Id==selected.Id)?ObjectHandles.Get(selected,1).Where(h=>Math.Sqrt(Math.Pow(h.Point.X-p.X,2)+Math.Pow(h.Point.Y-p.Y,2))<14).Select(h=>(ObjectHandles.Handle?)h).FirstOrDefault():null;
                if(_handle is null)
                {
                    if(hit is not null){if(additive){_session.ToggleSelection(hit.Id);_start=_last=null;_points.Clear();RefreshScreenStyleButtons();_dirty=_fullDamage=true;if(_session.Selected is not null)FocusScreenChrome();return;}else if(_session.SelectedIds.Count>1&&_session.SelectedIds.Contains(hit.Id))_selectionClickId=hit.Id;else _session.SelectedId=hit.Id;}
                    else{_marquee=true;_marqueeSelection=additive?_session.SelectedIds.ToArray():[];if(!additive)_session.SelectedId=null;_preview=new BoardObject{Type="rect",X=p.X,Y=p.Y,Width=1,Height=1,StrokeColor="#39735a",StrokeWidth=1,LineStyle="dashed",FillColor="none"};}
                }
                if(!_marquee&&_handle is null&&_session.SelectedObjects.Any(o=>o.IsLocked!=true))_objectDragArmed=true;else if(_handle is not null)_session.Begin();
                RefreshScreenStyleButtons();_manipulation=_handle is not null&&_session.SelectedIds.Count==1&&_session.Selected is { } o?DocumentCodec.Clone(o):null;
            }
            else if(ScreenShapeTools.Contains(_tool)||_tool=="tape"){_preview=Styled(new BoardObject{Type=_tool,X=p.X,Y=p.Y,Width=1,Height=1});UpdateScreenConstructionPreview(p,input.Shift);}
        }
        else if(_start is not null&&input.Kind is "move" or "up")
        {
            if(_tool=="select"&&!_marquee&&_session.Selected is { } selected&&_last is not null)
            {
                if(_handle?.Kind=="resize"&&_manipulation is not null)ObjectHandles.Resize(selected,_manipulation,_handle.Value.Index,p,true);
                else if(_handle?.Kind=="endpoint")ObjectHandles.MoveEndpoint(selected,_handle.Value.Index,input.Shift?ShapeConstruction.ConstrainLine(ObjectHandles.Endpoint(selected,1-_handle.Value.Index),p):p);
                else if(_handle?.Kind=="rotate"&&_manipulation is not null)selected.Rotation=_manipulation.Rotation+(Math.Atan2(p.Y-ObjectHandles.Center(selected).Y,p.X-ObjectHandles.Center(selected).X)-Math.Atan2(_start.Y-ObjectHandles.Center(selected).Y,_start.X-ObjectHandles.Center(selected).X))*180/Math.PI;
                else if(p.X!=_last.X||p.Y!=_last.Y)_session.PreviewMoveSelection(p.X-_last.X,p.Y-_last.Y);
            }
            else if(_preview is not null)
            {
                if(!_marquee)UpdateScreenConstructionPreview(p,input.Shift);
                else {ShapeConstruction.Drag(_preview,_start,p);if(_marquee){_preview.LineStyle=p.X<_start.X?"dashed":"solid";_preview.StrokeColor=p.X<_start.X?"#39735A":"#3976C4";}}
            }
            else if(_tool is "pen" or "highlighter" or "paint")
            {
                if(_points.Count==0||p.X!=_points[^1].X||p.Y!=_points[^1].Y)_points.Add(p);
                var snapped=_screenHold.Preview is not null;
                if(_snapEdge is null&&_screenHold.Move(p,1/_dpiScale,Now))
                {
                    if(snapped){DamageStrokeTail(true);_renderer.ResetLive();}
                    if(!_straightenTimer.IsEnabled)_straightenTimer.Start();
                }
            }
            if(regionalSelection)
            {
                DamageSelectedObjects();
                if(!_committedDirty||_committedDamage is not null)_committedDamage=_damage;
            }
            _last=p;
        }
        if(input.Kind=="up"&&_start is not null)
        {
            DamagePreview();var previewCommit=_preview is not null;
            var localAppend=(_tool is "pen" or "highlighter" or "paint"||previewCommit)&&!_marquee;
            var partialCommit=localAppend&&!_fullDamage&&(!_committedDirty||_committedDamage is not null);
            if(partialCommit&&!previewCommit)DamageStrokeTail(true);
            if(_marquee)DamageSelectedObjects();var strokeDamage=_damage;
            if(_marquee&&_preview is not null)_session.SetSelection(_session.VisibleObjects.Where(o=>WindowSelection.Matches(o,_start,p)).Select(o=>o.Id).Concat(_marqueeSelection));
            else if(_preview is not null)_session.AppendShape(_preview);
            else if(_points.Count>0&&_tool is "pen" or "highlighter" or "paint")
            {
                IReadOnlyList<InkPoint> points=_screenHold.Preview??_points;
                var bounds=VectorMath.ComputeBoundingBox(points,_width*_dpiScale);
                if(_tool=="pen"&&_screenHold.Shape==HeldShape.Line)
                {
                    var line=Styled(new BoardObject{Type="line",X=bounds.MinX,Y=bounds.MinY,Width=bounds.Width,Height=bounds.Height});
                    ObjectHandles.SetEndpoints(line,points[0],points[^1]);AppendScreenInk(line);
                }
                else
                {
                    var item=Styled(new BoardObject{Type=_tool=="pen"?"stroke":_tool,X=bounds.MinX,Y=bounds.MinY,Width=bounds.Width,Height=bounds.Height});
                    item.SetCompletedInkPoints(points);AppendScreenInk(item);
                }
            }
            _straightenTimer.Stop();_screenHold.Reset();_session.Commit();ClearObjectDrag();if(_marquee)DamageSelectedObjects();var committedDamage=_damage;RefreshScreenStyleButtons();_marquee=false;_points.Clear();_start=_last=null;_preview=null;_handle=null;_renderer.ResetLive();Changed();
            if(_tool=="select"&&_session.Selected is not null)FocusScreenChrome();
            if(partialCommit)
            {
                _damage=previewCommit?committedDamage:strokeDamage;
                _fullDamage=_damage is null;
                // Pen-up can rebuild the same dirty rectangle used by the live stroke.
                // The committed render target still contains the rest of the desktop.
                _committedDamage=_damage;
            }
        }
        if(_tool is "pen" or "highlighter" or "paint"){if(input.Kind!="up")DamageStrokeTail();}
        else {DamagePreview();if(!regionalSelection&&_preview is null&&input.Kind!="up")_fullDamage=true;if(regionalSelection||_tool=="eraser")_committedDirty=true;}
        _dirty=true;
    }
    private void UpdateScreenShapeCursor(InkPoint pointer)
    {
        BoardObject? selected=null;ObjectHandles.Handle? handle=null;
        if(_drawing&&_tool=="select"&&_session.SelectedIds.Count==1&&_session.Selected is {IsLocked:not true} o)
        {
            selected=_start is not null?_manipulation??o:o;
            handle=_start is not null?_handle:ObjectHandles.Get(o,1).Where(h=>Math.Sqrt(Math.Pow(h.Point.X-pointer.X,2)+Math.Pow(h.Point.Y-pointer.Y,2))<14).Select(h=>(ObjectHandles.Handle?)h).FirstOrDefault();
        }
        _overlay.SetManipulationCursor(selected,handle,_tool,_tool=="laser"?_laser.Color:_color);
    }
    private BoardObject Styled(BoardObject item)
    {item.StrokeColor=_color;if(item.Type=="line")item.Extension=_screenExtension;if(item.Type=="arrow"){item.SolidArrow=true;item.ArrowHeadLength=Math.Max(16,_width*2.5)*_dpiScale;item.ArrowHeadWidth=Math.Max(10,_width*2.2)*_dpiScale;}item.StrokeWidth=_width*_dpiScale;item.Opacity=_tool=="highlighter"?_opacity*.4:_opacity;item.LineStyle=_dash;if(item.Type is "rect" or "circle" or "triangle" or "quadrilateral" or "diamond" or "pentagon" or "star")item.FillColor=_fill;if(item.Type=="tape"){item.StrokeColor=item.FillColor="#F59E0B";item.IsRevealed=false;}return item;}
    private static double Now=>Stopwatch.GetTimestamp()/(double)Stopwatch.Frequency;
    private void UpdateScreenHeldInk(double now)
    {
        if(!IsActive||!_drawing||_start is null)return;
        var snapped=_screenHold.TryHold(_points,1/_dpiScale,now);
        if(!_screenHold.Waiting)_straightenTimer.Stop();
        if(!snapped)return;
        _renderer.ResetLive();
        DamageStrokeTail(true);
        _dirty=true;
    }
    private void DamageStrokeTail(bool entire=false)
    {
        // The newest sample changes only the last two Catmull-Rom segments. Include
        // their control hull so fast movement and curve overshoot cannot leave stale pixels.
        if(_points.Count==0)return;
        var start=entire?0:Math.Max(0,_points.Count-4);
        var left=_points[start].X;var top=_points[start].Y;var right=left;var bottom=top;
        for(var i=start+1;i<_points.Count;i++)
        {var point=_points[i];left=Math.Min(left,point.X);top=Math.Min(top,point.Y);right=Math.Max(right,point.X);bottom=Math.Max(bottom,point.Y);}
        var pad=Math.Max(right-left,bottom-top)/3+_width*_dpiScale+4;
        left=Math.Max(0,Math.Floor(left-pad));top=Math.Max(0,Math.Floor(top-pad));right=Math.Min(_overlay.Width,Math.Ceiling(right+pad));bottom=Math.Min(_overlay.Height,Math.Ceiling(bottom+pad));
        if(right>left&&bottom>top)AddScreenDamage(new(left,top,right-left,bottom-top));
    }
    private void Render()
    {
        using var trace=global::HeiBan.Windows.Diagnostics.InputLatencyTrace.Measure(global::HeiBan.Windows.Diagnostics.InputStage.ScreenRender);
        if(_target is null||_committed is null)return;
        var sceneSession=_circularEraser?.Preview??_session;
        var now=Now;
        _laser.Prune(now);
        var caneAnimating=_cane.NeedsAnimation(now);
        global::Windows.Foundation.Rect? caneDamage=null;
        if(Direct2DCanvasRenderer.CaneBounds(_cane,_viewport,now,_dpiScale) is { } caneBounds)
        {
            var left=Math.Max(0,Math.Floor(caneBounds.Left));var top=Math.Max(0,Math.Floor(caneBounds.Top));
            var right=Math.Min(_overlay.Width,Math.Ceiling(caneBounds.Right));var bottom=Math.Min(_overlay.Height,Math.Ceiling(caneBounds.Bottom));
            if(right>left&&bottom>top)caneDamage=new(left,top,right-left,bottom-top);
        }
        global::Windows.Foundation.Rect? laserDamage=null;
        if(_laser.Samples.Count>0)
        {
            var samples=_laser.Samples;
            var tip=samples[^1].Point;
            var minX=tip.X;var minY=tip.Y;var maxX=tip.X;var maxY=tip.Y;
            if(_laser.Mode!="point")
                foreach(var sample in samples)
                {
                    var point=sample.Point;
                    minX=Math.Min(minX,point.X);minY=Math.Min(minY,point.Y);
                    maxX=Math.Max(maxX,point.X);maxY=Math.Max(maxY,point.Y);
                }
            var radius=_laser.Mode=="point"?_laser.PointDiameter*1.2:Math.Max(_laser.PointDiameter*1.2,_laser.Width*4);
            var pad=radius*_dpiScale+4;
            var left=Math.Max(0,Math.Floor(minX-pad));var top=Math.Max(0,Math.Floor(minY-pad));
            var right=Math.Min(_overlay.Width,Math.Ceiling(maxX+pad));var bottom=Math.Min(_overlay.Height,Math.Ceiling(maxY+pad));
            if(right>left&&bottom>top)laserDamage=new(left,top,right-left,bottom-top);
        }
        global::Windows.Foundation.Rect? eraserDamage=null;
        if(_screenEraserPointer is { } cursor)
        {
            var radius=_eraserSize*_dpiScale/2+4;
            var left=Math.Max(0,Math.Floor(cursor.X-radius));var top=Math.Max(0,Math.Floor(cursor.Y-radius));
            var right=Math.Min(_overlay.Width,Math.Ceiling(cursor.X+radius));var bottom=Math.Min(_overlay.Height,Math.Ceiling(cursor.Y+radius));
            if(right>left&&bottom>top)eraserDamage=new(left,top,right-left,bottom-top);
        }
        global::Windows.Foundation.Rect? magnetDamage=null;
        if(_screenMagnetTarget is { } snap)
        {var left=Math.Max(0,Math.Floor(snap.X-10*_dpiScale));var top=Math.Max(0,Math.Floor(snap.Y-10*_dpiScale));var right=Math.Min(_overlay.Width,Math.Ceiling(snap.X+10*_dpiScale));var bottom=Math.Min(_overlay.Height,Math.Ceiling(snap.Y+10*_dpiScale));if(right>left&&bottom>top)magnetDamage=new(left,top,right-left,bottom-top);}
        if(_radialGesture.Visible)DamageRadial();
        global::Windows.Foundation.Rect? rulerDamage=GetRulerDamageRect();
        global::Windows.Foundation.Rect? compassDamage=GetCompassDamageRect();
        if(caneAnimating||_caneWasAnimating||!Nullable.Equals(_lastCaneDamage,caneDamage))
        {AddScreenDamage(_lastCaneDamage);AddScreenDamage(caneDamage);}
        var laserTip=_laser.Samples.Count==0?null:_laser.Samples[^1].Point;
        if(_laser.Mode!="point"||!ReferenceEquals(laserTip,_lastLaserTip))
        {AddScreenDamage(_lastLaserDamage);AddScreenDamage(laserDamage);}
        else AddScreenDamageIfMoved(_lastLaserDamage,laserDamage);
        AddScreenDamageIfMoved(_lastEraserDamage,eraserDamage);
        AddScreenDamageIfMoved(_lastMagnetDamage,magnetDamage);
        // Ruler and compass are painted into any intersecting damage. Their
        // unchanged bounds need not widen a pen update on another monitor.
        AddScreenDamageIfMoved(_lastRulerDamage,rulerDamage);
        AddScreenDamageIfMoved(_lastCompassDamage,compassDamage);
        if(!_dirty&&!_fullDamage&&!_benchmarkFullFrames&&_damage is null)return;
        var full=_fullDamage||_benchmarkFullFrames||_damage is null;
        var region=full?new global::Windows.Foundation.Rect(0,0,_overlay.Width,_overlay.Height):_damage!.Value;
        var blank=Color.FromArgb(_drawing?(byte)1:(byte)0,0,0,0);
        if(_committedDirty&&!_benchmarkFullFrames)
        {
            RebuildCommitted(sceneSession,blank);
        }
        // Both targets use the same device, BGRA format and 96 DPI; damage bounds are integral pixels.
        // Copy bitmap pixels without a sampling/compositing pass that can round translucent edge colors.
        if(!_benchmarkFullFrames)_target.CopyPixelsFromBitmap(_committed,(int)region.X,(int)region.Y,(int)region.X,(int)region.Y,(int)region.Width,(int)region.Height);
        using(var ds=_target.CreateDrawingSession())
        {
            if(_benchmarkFullFrames)
            {
                ds.Clear(blank);_renderer.Prune(sceneSession.Document.Objects);
                // A drag lives outside the document. The independent full-frame
                // reference must apply that displacement without using cached runs.
                if(_objectDrag is not null)
                {
                    foreach(var item in ScreenSceneObjects(sceneSession.VisibleObjects).OrderBy(o=>o.ZIndex))
                        _renderer.RenderPreview(ds,item,DragViewport(item),_overlay.Width,_overlay.Height);
                }
                else _renderer.RenderObjects(ds,ScreenSceneObjects(sceneSession.VisibleObjects),_viewport,_overlay.Width,_overlay.Height);
            }
            using var clip=ds.CreateLayer(1,region);
            if(_preview is not null)_renderer.RenderPreview(ds,_preview,_viewport,_overlay.Width,_overlay.Height);
            if(_points.Count>0&&_tool is "pen" or "highlighter" or "paint" or "lasso")
            {
                IReadOnlyList<InkPoint> livePoints=_screenHold.Preview??_points;
                _renderer.RenderWetInk(ds,livePoints,_viewport,_tool=="lasso"?"#39735A":_color,_tool=="lasso"?1:_width*_dpiScale,_tool=="highlighter"?_opacity*.4:_opacity,_tool=="lasso"?"dashed":_dash,new global::Windows.Foundation.Size(_overlay.Width,_overlay.Height));
            }
            if(_tool=="select"&&_textInput is null)foreach(var selected in _objectDrag?.Selected??_session.SelectedObjects)_renderer.RenderSelection(ds,selected,DragViewport(selected),_session.SelectedIds.Count==1);
            if(rulerDamage is { } rulerBounds&&DamageIntersects(region,rulerBounds))DrawRuler(ds);
            if(compassDamage is { } compassBounds&&DamageIntersects(region,compassBounds))_renderer.RenderCompass(ds,_compass,_viewport);
            _renderer.RenderLaser(ds,_laser,_viewport,now,_dpiScale);
            _renderer.RenderCane(ds,_cane,_viewport,now,_dpiScale);
            if(_screenMagnetTarget is { } target)ds.DrawCircle((float)target.X,(float)target.Y,(float)(7*_dpiScale),Direct2DCanvasRenderer.HexToColor("#10B981"),2);
            if(_radialGesture.Visible)_renderer.RenderRadialWheel(ds,RadialProfile,_radialGesture.Center,_radialGesture.Hover,_radialScale,IsScreenRadialToolActive,operateReturnsDrawing:!_drawing,toolColor:_=>_color);
            if(!_radialGesture.Holding&&_screenEraserPointer is { } eraser)_renderer.RenderHover(ds,eraser,true,_eraserSize*_dpiScale,_viewport);
        }
        var x=(int)region.X;var y=(int)region.Y;var width=(int)region.Width;var height=(int)region.Height;
        _overlay.PresentBitmap(_target,x,y,width,height);_presentedBytes+=(long)width*height*4;_renderedFrames++;_lastRenderTimestamp=Stopwatch.GetTimestamp();
        if(_pendingInkArrival!=0)
        {
            InputLatencyTrace.Record(InputStage.ScreenInkToPresent,Stopwatch.GetElapsedTime(_pendingInkArrival,_lastRenderTimestamp).TotalMilliseconds);
            _pendingInkArrival=0;
        }
        _captureOutput?.Present(_target);
        _dirty=false;_fullDamage=false;_damage=null;_caneWasAnimating=caneAnimating;_lastCaneDamage=caneDamage;_lastLaserDamage=laserDamage;_lastLaserTip=laserTip;_lastEraserDamage=eraserDamage;_lastMagnetDamage=magnetDamage;_lastRulerDamage=rulerDamage;_lastCompassDamage=compassDamage;
    }
    internal void ApplyCaneMuted(bool muted){_toolbarPreferences.CaneMuted=muted;}
    public void ApplySavingPreferences(){_saveTimer.Stop();if(_owner.AutoSaveEnabled&&IsActive&&!_stopping&&_session.IsDirty)_saveTimer.Start();}
    private void Changed(){_dirty=_fullDamage=_committedDirty=true;_committedDamage=null;RefreshScreenLayers();ApplySavingPreferences();}
    private void CancelGesture()
    {
        _pendingInkArrival=0;
        var hadDrag=_objectDrag is not null;ClearObjectDrag();_selectionClickId=null;
        CancelRadial();_constructionPointer=null;
        if(_cane.Point is not null){_cane.Clear();CaneSound.Stop();_dirty=true;}
        if(_laser.Samples.Count>0){_laser.Release();_dirty=true;}
        CancelCircularEraser();
        CommitScreenStyle();var committedChanged=_session.HasTransaction||hadDrag;var previewVisible=_preview is not null||_points.Count>0;
        _snapEdge=null;_rulerMoving=_rulerRotating=_rulerPivotMoving=false;FinishRulerStretch();_compassCenterMoving=_compassCenterMoved=_compassRadiusMoving=_compassPencilMoving=false;_compass.Prepare();_straightenTimer.Stop();_screenHold.Reset();DamagePreview();_session.Cancel();_curveAnchors.Clear();_marquee=false;_points.Clear();_start=_last=null;_preview=null;_handle=null;_renderer.ResetLive();
        if(committedChanged){_dirty=_fullDamage=_committedDirty=true;_damage=null;}else if(previewVisible){_dirty=true;_fullDamage=true;}
    }
    private async Task<bool> SaveAsync()
    {
        if(_circularEraser?.IsFinishing==true)await CompleteCircularEraserAsync();
        await _saveGate.WaitAsync();
        try{var snapshot=DocumentCodec.Clone(_session.Document);var generation=_session.Generation;var epoch=_session.DocumentEpoch;await Task.Run(()=>DocumentSessionManager.WriteAtomicAsync(_recoveryPath,DocumentCodec.Encode(snapshot)));if(epoch==_session.DocumentEpoch)_session.MarkSaved(generation,snapshot.Board.Revision);return true;}
        catch(Exception e){_status.Text=T("註記保存失敗，內容仍保留：")+e.Message;return false;}
        finally{_saveGate.Release();}
    }
    private async Task CaptureAsync()
    {
        if(_circularEraser?.IsFinishing==true)await CompleteCircularEraserAsync();
        if(!IsActive||_captureCancellation is not null)return;
        FinishScreenText();CancelGesture();StopOperateRadial();_laser.Clear();Render();AppWindow.Hide();
        using var cancellation=new CancellationTokenSource(TimeSpan.FromSeconds(60));_captureCancellation=cancellation;
        try
        {
            await Task.Delay(150,cancellation.Token);
            var epoch=_session.DocumentEpoch;var capture=await RegionScreenshotService.CaptureRegionAsync(cancellation.Token);
            if(capture is not null){await InsertScreenCaptureAsync(capture,epoch);_status.Text=T("截圖已加入螢幕畫布，可選取調整");}else _status.Text=T("已取消截圖");
        }
        catch(OperationCanceledException){_status.Text=T("截圖已取消或逾時");}
        catch(Exception e){_status.Text=T("截圖未完成：")+e.Message;}
        finally{_captureCancellation=null;if(IsActive&&!_stopping){AppWindow.Show();SyncOperateRadial();}}
    }
    private Task LaserSettingsAsync()
    {
        var panel=new StackPanel{Spacing=8,Width=350};panel.Children.Add(new TextBlock{Text=T("雷射設定"),FontSize=16});
        var modes=new[]{"point","shortTrail","line"};
        var mode=new ComboBox{Header=T("模式"),ItemsSource=new[]{T("光點"),T("短尾跡"),T("線條")},SelectedIndex=Math.Max(0,Array.IndexOf(modes,_laser.Mode)),HorizontalAlignment=HorizontalAlignment.Stretch};
        mode.SelectionChanged+=(_,_)=>{_laser.Mode=modes[Math.Max(0,mode.SelectedIndex)];_laser.Clear();_dirty=true;};
        panel.Children.Add(mode);

        var wheel=ToolbarUi.CreateColorWheel(_laser.Color,280);
        wheel.ColorChanged+=(_,e)=>{_laser.Color=$"#{e.NewColor.R:X2}{e.NewColor.G:X2}{e.NewColor.B:X2}{e.NewColor.A:X2}";_laser.Clear();_dirty=true;};
        panel.Children.Add(new PaletteEditor(_owner.ProfilePalette,()=>$"#{wheel.Color.R:X2}{wheel.Color.G:X2}{wheel.Color.B:X2}{wheel.Color.A:X2}",c=>wheel.Color=Direct2DCanvasRenderer.HexToColor(c),wheel));
        var wheelContainer=new StackPanel{Visibility=Visibility.Collapsed,Spacing=6,HorizontalAlignment=HorizontalAlignment.Center};
        wheelContainer.Children.Add(wheel);
        var toggleBtn=new Button{Content=T("▶ 進階色輪與色碼"),Padding=new Thickness(10,4,10,4),Margin=new Thickness(0,2,0,4),HorizontalAlignment=HorizontalAlignment.Left,FontSize=12};
        toggleBtn.Click+=(_,_)=>{var show=wheelContainer.Visibility!=Visibility.Visible;wheelContainer.Visibility=show?Visibility.Visible:Visibility.Collapsed;toggleBtn.Content=T(show?"▼ 收合色輪與色碼":"▶ 進階色輪與色碼");};
        panel.Children.Add(toggleBtn);
        panel.Children.Add(wheelContainer);

        var diameter=ToolbarUi.BrushSlider(T("光點直徑"),4,64,_laser.PointDiameter,1);
        diameter.ValueChanged+=(_,_)=>{_laser.PointDiameter=diameter.Value;_dirty=true;};
        panel.Children.Add(diameter);

        var width=ToolbarUi.BrushSlider(T("尾跡粗細"),1,32,_laser.Width,1);
        width.ValueChanged+=(_,_)=>{_laser.Width=width.Value;_dirty=true;};
        panel.Children.Add(width);

        var fade=ToolbarUi.BrushSlider(T("消退時間（秒）"),.1,5,_laser.FadeDuration,.1);
        fade.ValueChanged+=(_,_)=>{_laser.FadeDuration=fade.Value;_dirty=true;};
        panel.Children.Add(fade);

        var white=new CheckBox{Content=T("白色光芯"),IsChecked=_laser.WhiteCore};
        white.Checked+=(_,_)=>{_laser.WhiteCore=true;_dirty=true;};
        white.Unchecked+=(_,_)=>{_laser.WhiteCore=false;_dirty=true;};
        panel.Children.Add(white);

        var flyout=new Flyout{Content=panel};
        flyout.Closed+=async(_,_)=>await _owner.SaveTeachingSettingsAsync();
        var anchor=_buttons.TryGetValue("laser",out var b)?b:(_moreButton??_mode);
        ShowChromeFlyout(flyout,anchor);return Task.CompletedTask;
    }
    internal async Task ValidateNativeSessionAsync(string outputDirectory)
    {
        await StartAsync();DockChrome("top");SetChromeCollapsed(false);var before=_session.Document.Objects.Count;
        try
        {
            _tool="pen";SetDrawing(true);OnPointer(new("down",120,300));OnPointer(new("move",200,330));OnPointer(new("up",300,300));Render();
            if(_session.Document.Objects.Count!=before+1)throw new InvalidOperationException("螢幕筆畫未提交。");
            using(var target=new CanvasRenderTarget(CanvasDevice.GetSharedDevice(),_overlay.Width,_overlay.Height,96))
            {using(var ds=target.CreateDrawingSession()){ds.Clear(Color.FromArgb(0,0,0,0));_renderer.RenderObjects(ds,_session.DrawingObjects,_viewport,_overlay.Width,_overlay.Height);}await target.SaveAsync(Path.Combine(outputDirectory,"screen-annotations.png"),CanvasBitmapFileFormat.Png);}
            SetDrawing(false);Render();SetDrawing(true);Render();
            if(!_overlay.IsBelow(WinRT.Interop.WindowNative.GetWindowHandle(this)))throw new InvalidOperationException("模式切換後透明輸入層遮住控制列。");
            var interactions=await ValidateInteractionChangesAsync(outputDirectory);var previewPerformance=ValidatePreviewPerformance();var performance=ValidateStrokePerformance();var objectCommands=ValidateObjectCommands();var docking=ValidateChromeDocking();var text=await ValidateScreenTextAsync();
            var expanded=AppWindow.Size;SetChromeCollapsed(false);
            if(expanded.Height>62*_dpiScale)throw new InvalidOperationException("螢幕工具列不是60pt單排。");
            await Task.Delay(160);Activate();await Task.Delay(80);ShowBrushSettings();await Task.Delay(100);var brushPanel=_chromeFlyout is Microsoft.UI.Xaml.Controls.Flyout brushFlyout&&brushFlyout.Content is StackPanel brush&&brush.Width==360&&brush.Children.OfType<Microsoft.UI.Xaml.Controls.Slider>().Count()>=2;
            if(!brushPanel)throw new InvalidOperationException("共用色圓設定面板未接線："+(_chromeFlyout?.GetType().Name??"closed")+" / "+((_chromeFlyout as Flyout)?.Content is StackPanel actual?actual.Width.ToString():"no panel"));_chromeFlyout?.Hide();
            await LaserSettingsAsync();await Task.Delay(100);
            var settingsOutsideRoot=_chromeFlyout?.IsConstrainedToRootBounds==false;
            if(!settingsOutsideRoot)throw new InvalidOperationException("雷射設定被限制在工具列高度內。");
            _chromeFlyout?.Hide();
            if(!await SaveAsync())throw new InvalidOperationException("螢幕恢復檔保存失敗。");
            var restored=DocumentCodec.Decode(await File.ReadAllTextAsync(_recoveryPath));if(restored.Objects.Count!=before+1)throw new InvalidOperationException("螢幕恢復檔不一致。");
            await File.WriteAllTextAsync(Path.Combine(outputDirectory,"screen-result.json"),JsonSerializer.Serialize(new{success=true,width=_overlay.Width,height=_overlay.Height,addedObjects=restored.Objects.Count-before,controlsAboveOverlay=true,expandedWidth=expanded.Width,expandedHeight=expanded.Height,singleRow=true,brushPanel,dpiScale=_dpiScale,settingsOutsideRoot,interactions,previewPerformance,performance,objectCommands,docking,text}));
        }
        finally{await StopAsync();}
    }
    private async Task ExportAnnotationsAsync()
    {
        if(_circularEraser?.IsFinishing==true)await CompleteCircularEraserAsync();
        if(!IsActive)return;FinishScreenText();CancelGesture();
        var epoch=_session.DocumentEpoch;
        try
        {
            var picker=new global::Windows.Storage.Pickers.FileSavePicker{SuggestedFileName=T("螢幕註記")};
            WinRT.Interop.InitializeWithWindow.Initialize(picker,WinRT.Interop.WindowNative.GetWindowHandle(this));
            picker.FileTypeChoices.Add(T("可編輯註記"),new List<string>{".heiban"});picker.FileTypeChoices.Add(T("透明 PNG"),new List<string>{".png"});
            var file=await picker.PickSaveFileAsync();if(file is null||!IsCurrentScreenSession(epoch))return;
            if(file.FileType==".png"){
                using var target=new CanvasRenderTarget(CanvasDevice.GetSharedDevice(),_overlay.Width,_overlay.Height,96);
                using(var ds=target.CreateDrawingSession()){ds.Clear(Color.FromArgb(0,0,0,0));_renderer.RenderObjects(ds,_session.DrawingObjects,_viewport,_overlay.Width,_overlay.Height);}
                await target.SaveAsync(file.Path,CanvasBitmapFileFormat.Png);
            }else await DocumentSessionManager.WriteAtomicAsync(file.Path,DocumentCodec.Encode(_session.Document));
            _status.Text=T("註記已另存");
        }catch(Exception e){_status.Text=T("註記另存失敗：")+e.Message;}
    }
    public async Task<bool> StopAsync()
    {
        CancelChromeDrag();
        if(!IsActive)return true;if(_stopping)return false;RememberExternalFocus();_stopping=true;
        var originalContent=Content;var originalSize=AppWindow.Size;
        var ring=new ProgressRing{IsActive=true,Width=30,Height=30};
        try
        {
            StopOperateRadial();_radialSettings?.Close();CloseFloatingTeachingTools();_customizeToolbarWindow?.Close();_customizeToolbarWindow=null;CancelRadial();_radialSaveTimer.Stop();
            _saveTimer.Stop();_renderTimer.Stop();_focusRememberTimer.Stop();_chromeFlyout?.Hide();
            _captureCancellation?.Cancel();if(_circularEraser?.IsFinishing==true)await CompleteCircularEraserAsync();FinishScreenText();CancelGesture();
            _radialSaveTimer.Stop();await _owner.RadialTools.SaveAsync();
            // Replace only the chrome while the native annotation session is frozen.
            Content=new Border{Background=ChromeBrush(255,247,250,246),Padding=new Thickness(12),CornerRadius=new CornerRadius(16),Child=new StackPanel{FlowDirection=Localization.Strings.RightToLeft?FlowDirection.RightToLeft:FlowDirection.LeftToRight,Orientation=Orientation.Horizontal,Spacing=12,Children={ring,new TextBlock{Text=T("正在儲存…"),VerticalAlignment=VerticalAlignment.Center}}}};
            AppWindow.Resize(new SizeInt32((int)(320*_dpiScale),(int)(72*_dpiScale)));AppWindow.Show();Activate();await Task.Delay(32);
            if(!await SaveAsync())return false;
            if(_session.IsDirty){_status.Text=T("尚有變更");return false;}
            CloseCaptureOutput();IsActive=false;_renderTimer.Stop();_focusRememberTimer.Stop();_saveTimer.Stop();await SaveChromePreferencesAsync();_overlay.Hide();AppWindow.Hide();_laser.Clear();_committedDamage=null;_target?.Dispose();_target=null;_committed?.Dispose();_committed=null;_renderer.ClearCache();_sessionLease?.Dispose();_sessionLease=null;
            _owner.AppWindow.Show();_owner.Activate();return true;
        }
        catch(Exception error){_status.Text=T("註記保存失敗，內容仍保留：")+error.Message;return false;}
        finally{ring.IsActive=false;Content=originalContent;AppWindow.Resize(originalSize);_stopping=false;if(IsActive){SyncOperateRadial();_renderTimer.Start();_focusRememberTimer.Start();ApplySavingPreferences();RefreshMode();ShowChromeFlyout(new Flyout{Content=new TextBlock{Text=_status.Text,TextWrapping=TextWrapping.Wrap,MaxWidth=300}},_closeButton);}}
    }
    public void Dispose()
    {
        if(_disposed)return;CloseCaptureOutput();_quickPalette?.Dispose();StopOperateRadial();ClearObjectDrag();CloseFloatingTeachingTools();_customizeToolbarWindow?.Close();_customizeToolbarWindow=null;_radialSaveTimer.Stop();_radialSettings?.Close();CancelRadial();CancelCircularEraser();FinishScreenText();_disposed=true;_captureCancellation?.Cancel();_renderTimer.Stop();_focusRememberTimer.Stop();_straightenTimer.Stop();_saveTimer.Stop();_styleCommitTimer.Stop();_committedDamage=null;_target?.Dispose();_committed?.Dispose();_renderer.Dispose();_sessionLease?.Dispose();_sessionLease=null;_overlay.Dispose();Close();
    }
}
