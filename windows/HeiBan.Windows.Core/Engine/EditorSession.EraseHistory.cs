using HeiBan.Windows.Models;

namespace HeiBan.Windows.Engine;

public sealed partial class EditorSession
{
    private readonly record struct ErasedSlot(int Index,BoardObject Value);
    private sealed record EraseDelta(List<ErasedSlot> Removed,List<ErasedSlot> Inserted)
    {
        // Store snapshots only for removed objects and new fragments. Unchanged
        // objects may have been cloned by intervening undo/redo, so restore by
        // position in the original ordered list rather than by reference.
        public List<BoardObject> Restore(List<BoardObject> source,bool undo)
        {
            var remove=undo?Inserted:Removed;var add=undo?Removed:Inserted;
            var output=new List<BoardObject>(source.Count-remove.Count+add.Count);
            int r=0,a=0;
            for(int i=0;i<=source.Count;i++)
            {
                if(r<remove.Count&&remove[r].Index==i){r++;continue;}
                while(a<add.Count&&add[a].Index==output.Count)
                    output.Add(DocumentCodec.Clone(add[a++].Value));
                if(i<source.Count)output.Add(source[i]);
            }
            return output;
        }
    }

    public void CommitEraserPreview(List<BoardObject> result)
    {
        // The publisher preserves the identity and order of every survivor.
        // Reject a reorder before touching history. A mixed transaction still
        // uses the original full-document undo path.
        if(HasTransaction){Document.Objects=result;Commit();return;}
        var source=Document.Objects;
        var original=new HashSet<BoardObject>(source,ReferenceEqualityComparer.Instance);
        var removed=new List<ErasedSlot>();var inserted=new List<ErasedSlot>();
        int cursor=0;
        for(int i=0;i<result.Count;i++)
        {
            var item=result[i];
            if(!original.Contains(item)){inserted.Add(new(i,item.Snapshot()));continue;}
            while(cursor<source.Count&&!ReferenceEquals(source[cursor],item))
            {
                removed.Add(new(cursor,source[cursor].Snapshot()));cursor++;
            }
            if(cursor==source.Count)throw new InvalidOperationException("Eraser changed survivor order");
            cursor++;
        }
        for(;cursor<source.Count;cursor++)removed.Add(new(cursor,source[cursor].Snapshot()));
        if(removed.Count==0&&inserted.Count==0)return;
        var bytes=removed.Concat(inserted).Sum(slot=>32+DocumentSnapshot.EstimatedBytes(slot.Value));
        _undo.Add(new(null,bytes,Erase:new(removed,inserted)));
        _redo.Clear();Trim(_undo);Document.Objects=result;SelectedId=null;Generation++;
    }
}
