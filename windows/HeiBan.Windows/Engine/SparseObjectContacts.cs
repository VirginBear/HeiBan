using HeiBan.Windows.Models;
namespace HeiBan.Windows.Engine;

// UI-owned broad phase for whole-object erasing only. Survivors never change
// position or identity. Pixel erasing creates fragments and uses the full worker.
internal sealed class SparseObjectContacts
{
    private readonly (BoardObject? Item,VectorMath.RectBounds? Bounds)[] _slots;
    private readonly List<BoardObject> _candidates=[];
    private readonly List<int> _indices=[];
    internal SparseObjectContacts(List<BoardObject> source)
    {
        _slots=new (BoardObject?,VectorMath.RectBounds?)[source.Count];
        for(var i=0;i<source.Count;i++)
        {
            var item=source[i];
            _slots[i]=(item,RectangularEraser.CachedBounds(item));
        }
    }

    internal List<BoardObject> Select(List<InkPoint> points,InkPoint? previous,double radius)
    {
        var start=previous??points[0];
        double left=start.X,right=left,top=start.Y,bottom=top;
        foreach(var p in points)
        {
            left=Math.Min(left,p.X);right=Math.Max(right,p.X);
            top=Math.Min(top,p.Y);bottom=Math.Max(bottom,p.Y);
        }
        var sweep=new VectorMath.RectBounds(left-radius,top-radius,right+radius,bottom+radius);
        _indices.Clear();_candidates.Clear();
        for(int i=0;i<_slots.Length;i++)
        {
            var (item,bounds)=_slots[i];
            if(item is null||item.IsLocked==true||item.IsVisible==false||!item.IsErasable)continue;
            if(bounds is {} b&&!b.Intersects(sweep))continue;
            _indices.Add(i);_candidates.Add(item);
        }
        return _candidates;
    }

    internal List<BoardObject> Merge(List<BoardObject> survivors)
    {
        // Publisher returns original UI references in document order. Keep
        // every untouched object, including hidden items and other pages.
        int next=0;
        for(int i=0;i<_indices.Count;i++)
        {
            if(next<survivors.Count&&ReferenceEquals(_candidates[i],survivors[next]))next++;
            else _slots[_indices[i]]=default;
        }
        if(next!=survivors.Count)throw new InvalidOperationException("Unexpected object eraser fragment");
        var result=new List<BoardObject>(_slots.Length);
        foreach(var entry in _slots)if(entry.Item is {} item)result.Add(item);
        return result;
    }
}
