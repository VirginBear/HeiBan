using static HeiBan.Windows.Localization.Strings;
using HeiBan.Windows.Engine;
using Microsoft.UI.Text;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;

namespace HeiBan.Windows.Views;

internal sealed partial class TextDraftEditor
{
    private sealed record CharacterStyle(string Family,double Size,bool Bold,bool Italic,bool Underline,bool Strike,
        global::Windows.UI.Color Foreground,global::Windows.UI.Color Background);
    private static CharacterStyle? _copiedCharacterStyle;
    private double _formatUiScale=1;
    private bool _formatting;
    private int _formatStart,_formatEnd;
    private event Action? FormatReady;
    private static SolidColorBrush Brush(string color)=>new(Direct2DCanvasRenderer.HexToColor(color));
    private static Ellipse Swatch(string color)=>new(){Width=22,Height=22,Fill=Brush(color),Stroke=Brush("#899A90"),StrokeThickness=1};
    private static FrameworkElement Labeled(string title,UIElement content)=>new StackPanel{Spacing=4,Children={new TextBlock{Text=T(title),FontSize=12,Foreground=Brush("#63746A")},content}};
    private static ToolbarFlowPanel Flow(double width=530)=>new(){Orientation=Orientation.Horizontal,RunLength=width,Spacing=6};

    private void RefreshAppearance()
    {
        if(_draft is not { } draft)return;
        var paper=Brush(draft.Type=="sticky"&&draft.FillColor is null or "none"?"#FFF0AB":draft.FillColor??"none");
        Background=paper;Resources["TextControlBackgroundFocused"]=paper;Resources["TextControlBackgroundPointerOver"]=paper;
        var border=Brush(draft.TextBorderColor??"#39735A");BorderBrush=border;
        Resources["TextControlBorderBrushFocused"]=border;Resources["TextControlBorderBrushPointerOver"]=border;
        BorderThickness=new Thickness(Math.Max(1,Math.Min(Math.Min(draft.Width,draft.Height),Math.Max(0,draft.TextBorderWidth??0))*_displayScale));
        Opacity=Math.Clamp(draft.Opacity,.05,1);QueueLayoutPreview();
    }
    // Preserve the user's character range when focus moves into a toolbar picker.
    private ITextRange FormatTarget()
    {
        // Native positions already follow RichEdit line endings and UTF-16.
        // Avoid copying the entire document on every caret movement.
        return _formatStart==_formatEnd?TextDocument.Selection:TextDocument.GetRange(_formatStart,_formatEnd);
    }
    internal void ApplyCharacterFormat(Action<ITextCharacterFormat> apply)
    {
        _formatting=true;TextDocument.BatchDisplayUpdates();TextDocument.BeginUndoGroup();
        try
        {
            // Only expand a collapsed caret on a write. Reading toolbar state stays local during typing.
            var target=FormatTarget();
            if(target.StartPosition==target.EndPosition)
            {
                // Expand a detached range, never the actual caret or IME selection.
                var story=TextDocument.GetRange(0,0);
                story.Expand(TextRangeUnit.Story);
                if(story.EndPosition>1)target=story;
            }
            apply(target.CharacterFormat);
        }
        finally{TextDocument.EndUndoGroup();TextDocument.ApplyDisplayUpdates();_formatting=false;}
        FormatReady?.Invoke();QueueLayoutPreview();
    }

    internal FrameworkElement CreateFormatPage(bool vertical,UIElement? clickThrough=null,Action? focusEditor=null,double? formatScale=null,Action? layoutChanged=null)
    {
        _formatUiScale=formatScale??_displayScale;
        var axis=vertical?Orientation.Vertical:Orientation.Horizontal;
        var root=new StackPanel{Orientation=axis,Spacing=10,VerticalAlignment=VerticalAlignment.Center};
        Flyout? pickerPopup=null;
        var toggles=new List<(Button Button,Func<ITextCharacterFormat,bool> Active)>();
        var textSwatch=Swatch("#24533D");var highlightSwatch=Swatch("#FDE68A");
        Button? paste=null;ScrollViewer? scroll=null;var queued=false;
        var previewHost=new ContentControl{HorizontalContentAlignment=HorizontalAlignment.Stretch};
        previewHost.SizeChanged+=(_,e)=>{if(_layoutPreview is not null&&e.NewSize.Width>2)_layoutPreview.Width=Math.Max(100,e.NewSize.Width-2);};
        var tabs=new StackPanel{Orientation=Orientation.Horizontal,Spacing=6};
        tabs.VerticalAlignment=VerticalAlignment.Center;
        root.Children.Add(tabs);
        var pages=new Grid();root.Children.Add(pages);
        var character=new StackPanel{Orientation=axis,Spacing=8};
        var layout=new StackPanel{Orientation=axis,Spacing=10};
        var alignmentPanel=new StackPanel{Spacing=6};
        layout.Children.Add(alignmentPanel);
        var appearance=CreateAppearancePanel(vertical);
        var layoutButtons=new List<(Button Button,Func<bool> Active)>();
        var bodies=new FrameworkElement[]{character,layout,appearance};foreach(var body in bodies)pages.Children.Add(body);
        var nav=new List<Button>();
        for(var i=0;i<3;i++)
        {
            var index=i;var b=new Button{Content=T(new[]{"文字","排版","外觀"}[i]),Padding=new(10,5,10,5),AllowFocusOnInteraction=false};
            AutomationProperties.SetAutomationId(b,new[]{"text-tab-character","text-tab-layout","text-tab-appearance"}[i]);
            b.Click+=(_,_)=>ShowPage(index);nav.Add(b);tabs.Children.Add(b);
        }
        void ShowPage(int index)
        {
            for(var n=0;n<3;n++){bodies[n].Visibility=n==index?Visibility.Visible:Visibility.Collapsed;nav[n].Background=Brush(n==index?"#DCEBDD":"#F4F6F2");}

            if(scroll is not null&&scroll.IsLoaded)scroll.ChangeView(0,0,null,true);
            layoutChanged?.Invoke();
            _layoutPreviewVisible=index==1;QueueLayoutPreview();
            if(index==1&&previewHost.Content is null){previewHost.Content=CreateLayoutPreview();QueueLayoutPreview();}
        }
        var fontLabel=new TextBlock{MaxWidth=170,TextTrimming=TextTrimming.CharacterEllipsis};
        var size=new TextBox{Width=58,MaxLength=6,Padding=new(6,5,6,5),TextAlignment=TextAlignment.Center};
        AutomationProperties.SetName(size,T("文字大小"));AutomationProperties.SetAutomationId(size,"text-size");
        var changingUi=false;
        size.TextChanged+=(_,_)=>{
            if(!changingUi&&size.FocusState!=FocusState.Unfocused&&double.TryParse(size.Text,out var value)&&value is >=8 and <=144)
                ApplyCharacterFormat(f=>f.Size=(float)(value*_formatUiScale*.75));
        };
        size.KeyDown+=(_,e)=>{if(e.Key==global::Windows.System.VirtualKey.Enter){e.Handled=true;Refocus();}};
        size.LostFocus+=(_,_)=>FormatReady?.Invoke();
        ToolbarFlowPanel Group()=>new(){Orientation=Orientation.Horizontal,RunLength=vertical?220:4000,Spacing=3,VerticalAlignment=VerticalAlignment.Center};
        var fontRow=Group();character.Children.Add(fontRow);
        var font=Picker("字型",fontLabel,()=>CreateFontPicker(name=>{ApplyCharacterFormat(f=>f.Name=name);pickerPopup?.Hide();}));font.Width=156;
        fontRow.Children.Add(font);fontRow.Children.Add(size);
        var tools=Group();character.Children.Add(tools);
        void Toggle(string title,string glyph,Func<ITextCharacterFormat,bool> active,Action<ITextCharacterFormat> apply)
        {var b=ActionButton(title,glyph,()=>ApplyCharacterFormat(apply));tools.Children.Add(b);toggles.Add((b,active));}
        Toggle("粗體","B",f=>f.Bold==FormatEffect.On,f=>f.Bold=f.Bold==FormatEffect.On?FormatEffect.Off:FormatEffect.On);
        Toggle("斜體","I",f=>f.Italic==FormatEffect.On,f=>f.Italic=f.Italic==FormatEffect.On?FormatEffect.Off:FormatEffect.On);
        Toggle("底線","U",f=>f.Underline==UnderlineType.Single,f=>f.Underline=f.Underline==UnderlineType.Single?UnderlineType.None:UnderlineType.Single);
        Toggle("刪除線","S̶",f=>f.Strikethrough==FormatEffect.On,f=>f.Strikethrough=f.Strikethrough==FormatEffect.On?FormatEffect.Off:FormatEffect.On);
        fontRow.Children.Add(ActionButton("放大文字","A+",()=>ResizeSelectedText(2)));fontRow.Children.Add(ActionButton("縮小文字","A−",()=>ResizeSelectedText(-2)));
        void Choice(ToolbarFlowPanel row,string title,object content,Action apply,Func<bool> active)
        {
            var button=ActionButton(title,content,()=>{apply();QueueLayoutPreview();});
            row.Children.Add(button);layoutButtons.Add((button,active));
        }
        var colors=Group();character.Children.Add(colors);
        var textColor=Picker("文字顏色",textSwatch,()=>CreateColorPanel(Hex(FormatTarget().CharacterFormat.ForegroundColor),c=>ApplyCharacterFormat(f=>f.ForegroundColor=c)));
        AutomationProperties.SetAutomationId(textColor,"text-color");colors.Children.Add(textColor);
        var highlight=Picker("螢光底色",highlightSwatch,()=>CreateColorPanel(Hex(FormatTarget().CharacterFormat.BackgroundColor),c=>ApplyCharacterFormat(f=>f.BackgroundColor=c),()=>ApplyCharacterFormat(f=>f.BackgroundColor=_plainBackground)));
        AutomationProperties.SetAutomationId(highlight,"text-highlight");colors.Children.Add(highlight);
        var paper=Swatch("none");
        var background=Picker("背景顏色",paper,()=>CreateColorPanel(_draft?.FillColor??"none",
            c=>SetPaper(Hex(c)),()=>SetPaper("none")));
        void SetPaper(string color)
        {
            if(_draft is null)return;
            _draft.FillColor=color;RefreshAppearance();FormatReady?.Invoke();
        }
        AutomationProperties.SetAutomationId(background,"text-background");colors.Children.Add(background);
        colors.Children.Add(ActionButton("清除格式","Tx",()=>ApplyStyle(new(_draft?.FontFamily?.Split(',')[0]??"Microsoft JhengHei",(_draft?.FontSize??18)*_displayScale/_formatUiScale,false,false,false,false,Direct2DCanvasRenderer.HexToColor(_draft?.StrokeColor),_plainBackground))));
        colors.Children.Add(ActionButton("複製格式",new FontIcon{Glyph="\uE8C8",FontSize=15},()=>{_copiedCharacterStyle=CaptureStyle();FormatReady?.Invoke();}));
        paste=ActionButton("套用格式",new FontIcon{Glyph="\uE77F",FontSize=15},()=>{if(_copiedCharacterStyle is {} s)ApplyStyle(s);});colors.Children.Add(paste);

        var aligns=Flow();alignmentPanel.Children.Add(Labeled("水平對齊",aligns));
        foreach(var (title,value,glyph) in new[]{("靠左","left","\uE8E4"),("置中","center","\uE8E3"),("靠右","right","\uE8E2"),("左右對齊","justify","☰")})
        {
            bool Active()=>(_draft?.Align??"left")==value;
            Choice(aligns,title,T(title),()=>SetAlignment(value),Active);
            object icon=value=="justify"?glyph:new FontIcon{Glyph=glyph,FontSize=16};
            Choice(tools,title,icon,()=>SetAlignment(value),Active);
        }
        var valign=Flow();alignmentPanel.Children.Add(Labeled("垂直對齊",valign));
        foreach(var (title,value) in new[]{("靠上","top"),("垂直置中","center"),("靠下","bottom")})Choice(valign,title,T(title),()=>{if(_draft is not null)_draft.TextVerticalAlignment=value;},()=> (_draft?.TextVerticalAlignment??"top")==value);
        var direction=Flow();alignmentPanel.Children.Add(Labeled("書寫方向",direction));
        foreach(var (title,value) in new[]{("橫排","horizontal-tb"),("直排","vertical-rl")})Choice(direction,title,T(title),()=>{if(_draft is not null)_draft.TextDirection=value;},()=> (_draft?.TextDirection??"horizontal-tb")==value);
        previewHost.Width=vertical?220:320;
        layout.Children.Add(previewHost);
        ToolTipService.SetToolTip(previewHost,T("直排與垂直對齊顯示於預覽；輸入區保留橫排以支援輸入法與反白選字。"));
        scroll=new ScrollViewer{Content=root,HorizontalScrollMode=ScrollMode.Auto,HorizontalScrollBarVisibility=ScrollBarVisibility.Auto,
            VerticalScrollMode=ScrollMode.Auto,VerticalScrollBarVisibility=ScrollBarVisibility.Auto,MaxWidth=vertical?232:1320,MaxHeight=vertical?780:260};
        if(vertical){ResizeFlows(layout,220);ResizeFlows(appearance,220);}
        var selectedBrush=Brush("#DCEBDD");var normalBrush=Brush("#F4F6F2");
        ShowPage(0);
        void UpdateSelection()
        {
            queued=false;if(!IsLoaded||_awaitingInitialFormat)return;changingUi=true;
            try
            {
                var f=FormatTarget().CharacterFormat;fontLabel.Text=string.IsNullOrWhiteSpace(f.Name)?T("混合格式"):f.Name;
                var point=f.Size/.75/_formatUiScale;if(size.FocusState==FocusState.Unfocused)
                    size.Text=point>0&&double.IsFinite(point)?Math.Clamp(point,8,144).ToString("0.##"):"";
                textSwatch.Fill=new SolidColorBrush(f.ForegroundColor);highlightSwatch.Fill=new SolidColorBrush(f.BackgroundColor);
                paper.Fill=Background;
                void Mark(Button button,bool active)=>button.Background=active?selectedBrush:normalBrush;
                foreach(var (b,active) in layoutButtons)Mark(b,active());
                foreach(var (b,active) in toggles)Mark(b,active(f));if(paste is not null)paste.IsEnabled=_copiedCharacterStyle is not null;
            }
            finally{changingUi=false;}
        }
        void QueueUpdate(){if(queued)return;queued=true;DispatcherQueue.TryEnqueue(UpdateSelection);}
        void SelectionUpdated(object sender,RoutedEventArgs args)
        {
            if(_formatting)return;
            var range=TextDocument.Selection;
            var start=range.StartPosition;var end=range.EndPosition;
            _formatStart=start;_formatEnd=end;QueueUpdate();
        }
        scroll.Loaded+=(_,_)=>{SelectionChanged+=SelectionUpdated;FormatReady+=QueueUpdate;SelectionUpdated(this,new());};
        scroll.Unloaded+=(_,_)=>{SelectionChanged-=SelectionUpdated;FormatReady-=QueueUpdate;StopLayoutPreview();};return scroll;

        void Refocus(){focusEditor?.Invoke();Focus(FocusState.Programmatic);TextDocument.Selection.SetRange(_formatStart,_formatEnd);FormatReady?.Invoke();}
        Button ActionButton(string title,object content,Action action)
        {
            var b=new Button{Content=content,Padding=new(6,4,6,4),MinWidth=32,MinHeight=34,AllowFocusOnInteraction=false};
            AutomationProperties.SetName(b,T(title));ToolTipService.SetToolTip(b,T(title));b.Click+=(_,_)=>{action();Refocus();};return b;
        }
        Button Picker(string title,object content,Func<FrameworkElement> build)
        {
            var b=new Button{Content=content,Padding=new(6,4,6,4),MinHeight=34,AllowFocusOnInteraction=false};
            AutomationProperties.SetName(b,T(title));ToolTipService.SetToolTip(b,T(title));
            b.Click+=(_,_)=>{var popup=pickerPopup=new Flyout{Content=build(),OverlayInputPassThroughElement=clickThrough,ShouldConstrainToRootBounds=false};popup.Closed+=(_,_)=>{FlushColor();if(IsLoaded)Refocus();};popup.ShowAt(b);};return b;
        }
    }

    private static void ResizeFlows(DependencyObject root,double width)
    {
        if(root is ToolbarFlowPanel flow){flow.RunLength=width;flow.InvalidateMeasure();}
        for(var i=0;i<VisualTreeHelper.GetChildrenCount(root);i++)ResizeFlows(VisualTreeHelper.GetChild(root,i),width);
    }
    private FrameworkElement CreateFontPicker(Action<string> choose)
    {
        var panel=new StackPanel{Width=280,Spacing=6};var search=new AutoSuggestBox{PlaceholderText=T("搜尋字型")};
        var list=new ListView{Height=200,SelectionMode=ListViewSelectionMode.None,IsItemClickEnabled=true,ItemsSource=InstalledFonts.Value};
        search.TextChanged+=(_,_)=>list.ItemsSource=InstalledFonts.Value.Where(n=>n.Contains(search.Text,StringComparison.CurrentCultureIgnoreCase)).Take(100).ToArray();
        list.ItemClick+=(_,e)=>choose((string)e.ClickedItem);panel.Children.Add(search);panel.Children.Add(list);return panel;
    }
    private Action? _pendingColor;
    private void FlushColor()
    {
        var update=_pendingColor;
        _pendingColor=null;
        if(IsLoaded)update?.Invoke();
    }
    private FrameworkElement CreateColorPanel(string color,Action<global::Windows.UI.Color> apply,Action? clear=null)
    {
        var panel=new StackPanel{Width=280,Spacing=8};var quick=Flow(260);var picker=ToolbarUi.CreateColorWheel(color);
        foreach(var c in new[]{"#24533D","#000000","#FFFFFF","#EF4444","#FDE68A","#60A5FA","#34D399","#F472B6"})
        {
            var b=new Button{Content=Swatch(c),Padding=new(4)};
            b.Click+=(_,_)=>
            {
                picker.Color=Direct2DCanvasRenderer.HexToColor(c);
                _pendingColor=null;
                apply(picker.Color);
            };
            quick.Children.Add(b);
        }
        panel.Children.Add(quick);
        if(clear is not null)
        {
            var b=new Button{Content=T("無色")};
            b.Click+=(_,_)=>{_pendingColor=null;clear();};panel.Children.Add(b);
        }
        panel.Children.Add(picker);
        picker.ColorChanged+=(_,e)=>
        {
            // Wheel drags can deliver several colors before the UI thread can paint.
            var queued=_pendingColor is not null;
            var value=e.NewColor;
            _pendingColor=()=>apply(value);
            if(!queued&&!DispatcherQueue.TryEnqueue(FlushColor))FlushColor();
        };
        panel.Unloaded+=(_,_)=>FlushColor();
        return panel;
    }
    private double PointSize(ITextCharacterFormat f)=>Math.Clamp(f.Size/.75/_formatUiScale,8,144);
    private void ResizeSelectedText(double amount)=>ApplyCharacterFormat(f=>f.Size=(float)(Math.Clamp(PointSize(f)+amount,8,144)*_formatUiScale*.75));
    private CharacterStyle CaptureStyle(){var f=FormatTarget().CharacterFormat;return new(f.Name,PointSize(f),f.Bold==FormatEffect.On,f.Italic==FormatEffect.On,f.Underline==UnderlineType.Single,f.Strikethrough==FormatEffect.On,f.ForegroundColor,f.BackgroundColor);}
    private void ApplyStyle(CharacterStyle s)=>ApplyCharacterFormat(f=>{f.Name=s.Family;f.Size=(float)(s.Size*_formatUiScale*.75);f.Bold=s.Bold?FormatEffect.On:FormatEffect.Off;f.Italic=s.Italic?FormatEffect.On:FormatEffect.Off;f.Underline=s.Underline?UnderlineType.Single:UnderlineType.None;f.Strikethrough=s.Strike?FormatEffect.On:FormatEffect.Off;f.ForegroundColor=s.Foreground;f.BackgroundColor=s.Background;});
    private void SetAlignment(string alignment)
    {if(_draft is null)return;_draft.Align=alignment;TextDocument.GetRange(0,Text.Length).ParagraphFormat.Alignment=alignment switch{"center"=>ParagraphAlignment.Center,"right"=>ParagraphAlignment.Right,"justify"=>ParagraphAlignment.Justify,_=>ParagraphAlignment.Left};QueueLayoutPreview();}
    private FrameworkElement CreateAppearancePanel(bool vertical)
    {
        if(_draft is not {} draft)return new StackPanel();var panel=new StackPanel{Orientation=vertical?Orientation.Vertical:Orientation.Horizontal,Spacing=10};var colors=Flow();panel.Children.Add(colors);
        void ColorControl(string title,string current,Action<string> set,bool clear=false)
        {
            var swatch=Swatch(current);var b=new Button{Content=swatch};AutomationProperties.SetName(b,T(title));
            b.Click+=(_,_)=>{var popup=new Flyout{ShouldConstrainToRootBounds=false};popup.Content=CreateColorPanel(current,c=>{current=Hex(c);set(current);swatch.Fill=new SolidColorBrush(c);RefreshAppearance();},clear?()=>{current="none";set(current);swatch.Fill=Brush("none");RefreshAppearance();}:null);popup.Closed+=(_,_)=>{if(IsLoaded)Focus(FocusState.Programmatic);};popup.ShowAt(b);};colors.Children.Add(Labeled(title,b));
        }
        ColorControl("邊框顏色",draft.TextBorderColor??"#39735A",c=>draft.TextBorderColor=c);
        var width=new NumberBox{Header=T("邊框粗細"),Minimum=0,Maximum=12,Value=(draft.TextBorderWidth??0)*_displayScale/_formatUiScale,Width=140,SpinButtonPlacementMode=NumberBoxSpinButtonPlacementMode.Compact};
        width.ValueChanged+=(_,e)=>{if(double.IsFinite(e.NewValue)){draft.TextBorderWidth=e.NewValue*_formatUiScale/_displayScale;RefreshAppearance();}};
        var style=new ComboBox{Header=T("邊框樣式"),ItemsSource=new[]{T("實線"),T("虛線"),T("點線")},SelectedIndex=draft.TextBorderStyle=="dashed"?1:draft.TextBorderStyle=="dotted"?2:0,Width=140};
        style.SelectionChanged+=(_,_)=>{draft.TextBorderStyle=new[]{"solid","dashed","dotted"}[Math.Max(0,style.SelectedIndex)];QueueLayoutPreview();};
        var row=Flow();row.Children.Add(width);row.Children.Add(style);panel.Children.Add(row);var opacity=ToolbarUi.BrushSlider(T("透明度"),5,100,draft.Opacity*100,1);
        opacity.ValueChanged+=(_,e)=>{draft.Opacity=e.NewValue/100;RefreshAppearance();};opacity.Width=200;panel.Children.Add(opacity);ToolTipService.SetToolTip(opacity,T("背景與邊框套用至整個文字方塊。"));return panel;
    }
}
