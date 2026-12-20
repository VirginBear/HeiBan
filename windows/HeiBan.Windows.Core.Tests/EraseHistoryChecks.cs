using HeiBan.Windows.Engine;
using HeiBan.Windows.Models;

static class EraseHistoryChecks
{
    internal static void Run(Action<bool,string> check)
    {
        var random=new Random(117);
        for(int trial=0;trial<100;trial++)
        {
            var editor=new EditorSession();
            var original=Enumerable.Range(0,16).Select(i=>new BoardObject{Id=$"old{i}",Type="stroke",X=i}).ToList();
            editor.Open(new(){Objects=original});
            var preview=new List<BoardObject>();
            foreach(var item in original)
            {
                if(trial!=0&&random.Next(2)==1){preview.Add(item);continue;}
                var count=trial==0?0:random.Next(4);
                for(int i=0;i<count;i++)preview.Add(new(){Id=$"{item.Id}-{i}",Type="stroke",X=i*10});
            }
            string State(IEnumerable<BoardObject> list)=>string.Join(",",list.Select(o=>$"{o.Id}/{o.X}"));
            var before=State(original);var after=State(preview);
            editor.CommitEraserPreview(preview);
            check(State(editor.Document.Objects)==after&&editor.Generation==1,"Erase commit");
            if(preview.Count>0)
            {
                editor.Begin();editor.Document.Objects[0].X+=42;editor.Commit();editor.Undo();
            }
            editor.Undo();check(State(editor.Document.Objects)==before,"Undo mixed deletes and fragments after a snapshot");
            editor.Redo();check(State(editor.Document.Objects)==after,"Redo exact erase order");
            editor.Undo();check(State(editor.Document.Objects)==before,"Repeat undo");
        }
    }
}
