using System.Text.Json;
using HeiBan.Windows.Engine;
using HeiBan.Windows.Models;

internal static class CanvasGeometryChecks
{
    internal static void Run(Action<bool,string> check)
    {
        var extra = JsonSerializer.SerializeToElement("future");
        var samples = new[] { new InkPoint(0,0,.2),new InkPoint(100,0,.6),new InkPoint(101,0,.9) };
        foreach (var sample in samples)
        {
            sample.TiltX=9;
            sample.ExtraFields=new() { ["futurePoint"]=extra };
        }
        var ink = new BoardObject { Type="pen", StrokeWidth=2, X=900, Y=900,
            ExtraFields=new() { ["futureStroke"]=extra } };
        ink.SetCompletedInkPoints(samples);
        var path = CurvePreview.ForObject(ink);
        check(path.Bounds.MaxX>101.1 && path.Points.Last().Pressure==.9 &&
            path.Points.Last().ExtraFields!.ContainsKey("futurePoint"),"Curve lost overshoot or sample fields");
        check(!WindowSelection.Matches(ink,new(-1,-1),new(102,1)), "Window ignored overshoot");
        check(WindowSelection.Matches(ink,new(-1,-1),new(path.Bounds.MaxX+1,1)), "Window excluded touching stroke");
        check(WindowSelection.Matches(ink,new(60,1),new(50,2)), "Crossing missed segment with both anchors outside");
        check(!WindowSelection.Matches(ink,new(60,1.01),new(50,2)), "Crossing admitted disjoint ink");
        var transformed = new EditorSession();
        transformed.Open(new() { Objects=[ink] });
        transformed.SelectedId=ink.Id;
        transformed.PreviewMoveSelection(0,50);
        check(WindowSelection.Matches(ink,new(60,49),new(50,51)) &&
            !WindowSelection.Matches(ink,new(60,-1),new(50,1)), "Preview offset ignored");
        transformed.Cancel();

        foreach (var board in new[]{false,true})
        {
            var session=new EditorSession();
            session.Open(DocumentCodec.Clone(transformed.Document));
            var original=session.Document.Objects.Single();
            original.X=0; original.Y=0; original.Width=100; original.Height=0;
            original.Rotation=90; original.FlipX=true;
            session.Begin();
            var changed=board
                ? session.EraseFootprintChanged(EraserFootprint.Rectangle(44,-6,56,6),false)
                : session.EraseChanged(new(50,0),6,false);
            session.Commit();
            var parts=session.Document.Objects;
            check(changed && parts.Count==2 && parts.All(p=>!p.HasOrientationTransform &&
                p.Id!=original.Id && p.ParsedPoints.All(q=>Math.Abs(q.X-50)<1e-8 &&
                q.TiltX==9 && q.ExtraFields!.ContainsKey("futurePoint"))),"Transformed fragment or point metadata lost");
            check(parts[0].Id!=parts[1].Id && parts.All(p=>p.ExtraFields!.ContainsKey("futureStroke") &&
                !ReferenceEquals(p.ExtraFields,original.ExtraFields)), "Fragments share mutable stroke metadata");
            var saved=DocumentCodec.Decode(DocumentCodec.Encode(session.Document));
            check(saved.Objects.Count==2 && saved.Objects.All(p=>p.ParsedPoints.Count>1 &&
                p.ParsedPoints[0].ExtraFields!.ContainsKey("futurePoint")), "Fragment export lost point data");
            session.Undo();
            check(session.Document.Objects.Single().Id==original.Id && !session.CanUndo &&
                session.Document.Objects[0].ParsedPoints[1].Pressure==.6,"Erase undo lost the original stroke");
            session.Redo();
            check(session.Document.Objects.Count==2 && !session.CanRedo, "Erase redo failed");
        }

        var grid=new EditorSession();
        var document=new HeiBanDocument();
        for(var i=0;i<550;i++)document.Objects.Add(new(){Type="rect",X=4000+i*20,Y=4000,Width=10,Height=10});
        var across=new BoardObject{ Type="stroke", StrokeWidth=2 };
        across.SetCompletedInkPoints([new(160,256),new(352,256)]);
        document.Objects.Add(across);
        grid.Open(document);
        grid.EnableEraserCandidateIndex();
        check(grid.EraseChanged(new(256,256),8,false) && grid.EraserCandidateVisits==1 &&
            grid.Document.Objects.Count==552, "Repeated multi-cell candidate split more than once");
        check(grid.EraseChanged(new(190,256),8,true) && grid.EraseChanged(new(320,256),8,true) &&
            grid.Document.Objects.Count==550,"Next contact missed fragments");
        check(!grid.EraseChanged(new(256,256),8,true), "Stale hit survived a new query");

        var view = new ObjectViewportCache();
        var order = grid.DrawingObjects;
        var world = new VectorMath.RectBounds(0,0,100,100);
        var target = document.Objects[0];
        target.X=target.Y=30;
        var first = view.Query(order,world);
        check(first.Single()==target && ReferenceEquals(first,view.Query(order,world)), "Stable viewport was rebuilt");
        target.IsVisible=false;
        check(!view.Query(order,world).Any(), "Cached viewport ignored visibility");
        target.IsVisible=true;
        target.X=2200;
        check(!view.Query(order,world).Any() && first.Single()==target, "Moved object leaked or older view mutated");
        check(view.Query(order,new(2150,0,2250,100)).Single()==target, "Pan reused the last viewport");
        target.X=30;
        check(view.Query(order,world).Single()==target,"Viewport lost an object after movement");
    }
}
