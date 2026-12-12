namespace KeyboundPilot;

public sealed class TargetMotion
{
    private readonly Dictionary<uint,(int X,int Y,long Moved)> positions=[];
    public void Clear()=>positions.Clear();
    public IReadOnlyList<KtgWord> Update(long now,IReadOnlyList<KtgWord> words)
    {
        foreach(var id in positions.Keys)
        {
            var visible=false;
            for(var i=0;i<words.Count;i++)
                if(words[i].Visible && words[i].EntityId==id){visible=true;break;}
            if(!visible)positions.Remove(id);
        }
        if(words.Count==0)return [];
        var result=new KtgWord[words.Count];
        for(var i=0;i<words.Count;i++)
        {
            var word=words[i];
            var moving=false;
            if(word.Visible && word.ScreenY>0)
            {
                var known=positions.TryGetValue(word.EntityId,out var prior);
                var moved=known?prior.Moved:long.MinValue;
                if(known && (Math.Abs(word.ScreenX-prior.X)>=2 || Math.Abs(word.ScreenY-prior.Y)>=2))moved=now;
                // Retain the baseline until a meaningful change, so slow movement accumulates.
                if(!known || moved==now)positions[word.EntityId]=(word.ScreenX,word.ScreenY,moved);
                moving=moved!=long.MinValue && now-moved<=2000;
            }
            result[i]=word.Moving==moving?word:word with {Moving=moving};
        }
        return result;
    }
}
