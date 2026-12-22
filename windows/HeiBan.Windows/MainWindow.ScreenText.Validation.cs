#if HEIBAN_RELEASE_VALIDATION
using HeiBan.Windows.Engine;
using HeiBan.Windows.Models;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Shapes;
using global::Windows.ApplicationModel.DataTransfer;

namespace HeiBan.Windows;

public partial class MainWindow
{
    private async Task<object> ValidateExternalTextAsync()
    {
        Direct2DCanvasRenderer.ValidateTextRibbonLayout();
        await OpenAsync(new(){Board=new(){Title="Text editing QA",CanvasMode="fixed",CanvasWidth=640,CanvasHeight=480}});
        foreach(var type in new[]{"text","sticky"})
        {
            StartText(new(){Type=type,Text="",Width=60,Height=24,X=90,Y=100,FontSize=18},true);
            await Task.Delay(160);
            if(_editor is null||_editor.FocusState==FocusState.Unfocused||_editor.ActualHeight<84||_editor.Padding.Left<1)
                throw new InvalidOperationException($"Missing focused input area for {type}");
            _editor.ApplyCharacterFormat(f=>f.ForegroundColor=Microsoft.UI.Colors.Red);
            var caret=_editor.TextDocument.Selection;
            caret.TypeText("A");
            await Task.Delay(40);
            if(!_editor.TextDocument.GetRange(0,1).CharacterFormat.ForegroundColor.Equals(Microsoft.UI.Colors.Red))
                throw new InvalidOperationException("Empty draft lost its chosen color.");
            _editor.ApplyCharacterFormat(f=>f.ForegroundColor=Microsoft.UI.Colors.Blue);
            if(!_editor.TextDocument.GetRange(0,1).CharacterFormat.ForegroundColor.Equals(Microsoft.UI.Colors.Blue))
                throw new InvalidOperationException("Single character missed whole-box formatting.");
            caret.TypeText("\rB");
            await Task.Delay(50);
            if(_editor.Text!="A\nB"||caret.StartPosition!=3||caret.EndPosition!=3)
                throw new InvalidOperationException($"Unexpected {type} line break or caret {caret.StartPosition}.");
            FinishText(false);
        }
        var package=new DataPackage();
        package.SetText("外部文字\r\nABC 😀");
        var count=_session.Document.Objects.Count;
        await PasteObjectContentAsync(package.GetView());
        await Task.Delay(200);
        if(_editor is null||_editingObject is null||_session.Document.Objects.Count!=count)
            throw new InvalidOperationException("External text must enter an isolated text draft.");
        if(_editor.Text!="外部文字\nABC 😀")throw new InvalidOperationException("Plain text paste lost Unicode or line breaks.");
        var colorButton=FindEditingControl<Button>(TextToolbarPage.Content as DependencyObject,
            button=>AutomationProperties.GetAutomationId(button)=="text-color");
        if(colorButton?.Content is not Ellipse)throw new InvalidOperationException("Text color must use a circle.");
        foreach(var id in new[]{"text-tab-character","text-background","text-highlight"})
        {
            var quick=FindEditingControl<Button>(TextToolbarPage.Content as DependencyObject,
                button=>AutomationProperties.GetAutomationId(button)==id);
            if(quick is null||quick.ActualWidth<=0||quick.ActualHeight<=0)
                throw new InvalidOperationException("Missing primary text control "+id);
        }
        var stripHeight=TextToolbarPage.ActualHeight;
        if(stripHeight<=0||stripHeight>64||_editor.FocusState==FocusState.Unfocused)
            throw new InvalidOperationException($"Editor focus={_editor.FocusState}, text strip height={stripHeight}");
        var format=_editor.TextDocument.GetRange(0,2).CharacterFormat;
        format.ForegroundColor=Microsoft.UI.Colors.Red;
        format.Size=30;
        _editingObject.FillColor="#FFF0AB";
        _editingObject.TextBorderColor="#FF0000";
        _editingObject.TextBorderWidth=3;
        _editingObject.TextBorderStyle="dashed";
        _editingObject.Align="justify";
        FinishText();
        var text=_session.Selected??throw new InvalidOperationException("Pasted text was not committed.");
        if(text.Type!="text"||text.Text!="外部文字\nABC 😀"||text.RichTextSpans?.First().Color!="#FF0000")
            throw new InvalidOperationException("Pasted text formatting did not commit.");
        _session.Undo();
        if(_session.Document.Objects.Count!=count)throw new InvalidOperationException("Paste must create one undo transaction.");
        _session.Redo();
        var reopened=DocumentCodec.Clone(_session.Document);
        await OpenAsync(reopened);
        text=_session.Document.Objects.Single();
        StartText(text);
        await Task.Delay(200);
        if(_editingObject?.TextBorderWidth!=3||_editor!.TextDocument.GetRange(0,2).CharacterFormat.Size!=30)
            throw new InvalidOperationException("Reopening lost text formatting or its border.");
        _editor.TextDocument.Selection.SetRange(0,2);
        await Task.Delay(50);
        _editor.ApplyCharacterFormat(f=>f.BackgroundColor=Microsoft.UI.Colors.Yellow);
        if(!_editor.TextDocument.GetRange(0,2).CharacterFormat.BackgroundColor.Equals(Microsoft.UI.Colors.Yellow)||
            _editor.TextDocument.GetRange(3,4).CharacterFormat.BackgroundColor.Equals(Microsoft.UI.Colors.Yellow))
            throw new InvalidOperationException("Highlight scope affected unselected text.");
        _editor.TextDocument.Selection.SetRange(2,2);
        await Task.Delay(50);
        _editor.ApplyCharacterFormat(f=>f.Italic=Microsoft.UI.Text.FormatEffect.On);
        if(_editor.TextDocument.GetRange(0,_editor.Text.Length).CharacterFormat.Italic!=Microsoft.UI.Text.FormatEffect.On)
            throw new InvalidOperationException("Whole text scope missed characters.");
        _editor.TextDocument.Selection.SetRange(3,4);
        await Task.Delay(60);
        _editor.ApplyCharacterFormat(f=>f.Bold=Microsoft.UI.Text.FormatEffect.On);
        if(_editor.TextDocument.GetRange(3,4).CharacterFormat.Bold!=Microsoft.UI.Text.FormatEffect.On||
           _editor.TextDocument.GetRange(0,1).CharacterFormat.Bold==Microsoft.UI.Text.FormatEffect.On)
            throw new InvalidOperationException("New selection did not leave whole-box formatting.");
        _editor.TextDocument.Selection.SetRange(0,0);
        _editor.SyncStyle(_editingObject!);
        if(!_editor.TextDocument.Selection.CharacterFormat.ForegroundColor.Equals(Microsoft.UI.Colors.Red))
            throw new InvalidOperationException("Reopened insertion color disagrees with restored text.");
        async Task<double> MeasureFormatAsync(bool changeSize)
        {
            var times=new double[40];
            for(var i=0;i<times.Length;i++)
            {
                var start=System.Diagnostics.Stopwatch.GetTimestamp();
                _editor.ApplyCharacterFormat(f=>
                {
                    if(changeSize)f.Size=14+i%2;
                    else f.ForegroundColor=i%2==0?Microsoft.UI.Colors.Red:Microsoft.UI.Colors.Blue;
                });
                times[i]=System.Diagnostics.Stopwatch.GetElapsedTime(start).TotalMilliseconds;
                await Task.Delay(16);
            }
            Array.Sort(times);
            return times[37];
        }
        _editor.Text=new string('x',300);
        _editor.TextDocument.Selection.SetRange(10,10);
        await Task.Delay(50);
        var size300P95Ms=await MeasureFormatAsync(true);
        var color300P95Ms=await MeasureFormatAsync(false);
        _editor.Text=new string('x',20000);
        _editor.TextDocument.Selection.SetRange(10,10);
        await Task.Delay(50);
        var size20kP95Ms=await MeasureFormatAsync(true);
        var color20kP95Ms=await MeasureFormatAsync(false);
        var all=_editor.TextDocument.GetRange(0,20000).CharacterFormat;
        if(all.Size!=15||!all.ForegroundColor.Equals(Microsoft.UI.Colors.Blue)||_editor.TextDocument.Selection.StartPosition!=10)
            throw new InvalidOperationException("Live format did not cover the box or moved the caret.");
        var longDraft=DocumentCodec.Clone(_editingObject!);
        _editor.ReadDraft(longDraft);
        var formatReads=_editor.LastFormatRunReads;
        if(longDraft.Text?.Length!=20000||formatReads>8)
            throw new InvalidOperationException("Long text formats must be read by runs, not by characters.");
        FinishText(false);
        return new{emptyDraftFocus=true,newlineCaret=true,singleCharacter=true,plainText=true,unicode=true,draftIsolated=true,colorCircle=true,partialFormatting=true,
            appearanceReopens=true,singleUndo=true,highlightScope=true,wholeTextScope=true,longTextLength=20000,formatReads,stripHeight,size300P95Ms,color300P95Ms,size20kP95Ms,color20kP95Ms};
    }

    internal static T? FindEditingControl<T>(DependencyObject? root,Func<T,bool> predicate) where T:DependencyObject
    {
        if(root is null)return null;
        if(root is T match&&predicate(match))return match;
        for(var i=0;i<VisualTreeHelper.GetChildrenCount(root);i++)
            if(FindEditingControl(VisualTreeHelper.GetChild(root,i),predicate) is { } found)return found;
        return null;
    }
}
#endif
