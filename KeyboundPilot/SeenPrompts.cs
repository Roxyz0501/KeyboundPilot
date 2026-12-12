namespace KeyboundPilot;

public readonly record struct PromptDisplay(uint EntityId,string Word,bool TextVisible);

/// <summary>Only retain observations for current entity/reading pairs (at most 20 slots).</summary>
public sealed class SeenPrompts
{
    private readonly Dictionary<uint,string> seen=[];
    public void Clear()=>seen.Clear();
    public void Update(IReadOnlyList<KtgWord> current,IReadOnlyList<PromptDisplay> display)
    {
        foreach(var pair in seen)
            if(!Visible(current,pair.Key,pair.Value))seen.Remove(pair.Key);
        for(var i=0;i<display.Count;i++)
        {
            var observation=display[i];
            if(observation.TextVisible && Visible(current,observation.EntityId,observation.Word))
                seen[observation.EntityId]=observation.Word;
        }
    }
    private static bool Visible(IReadOnlyList<KtgWord> current,uint id,string text)
    {
        for(var i=0;i<current.Count;i++)
        {
            var word=current[i];
            if(word.Visible && word.EntityId==id && word.Word==text)return true;
        }
        return false;
    }
    public bool Eligible(KtgWord word,bool excludeUnseen) => word.Visible && word.Word.Length>0 && (!excludeUnseen || Contains(word));
    public bool Contains(KtgWord word)=>seen.TryGetValue(word.EntityId,out var text) && text==word.Word;
}
