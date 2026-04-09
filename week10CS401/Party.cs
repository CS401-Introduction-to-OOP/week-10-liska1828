namespace week10CS401;
using System.Collections;

public class Party : IEnumerable<Characters>
{
    private List<Characters> characters = new List<Characters>();
    
    public void Add(Characters character)
    {
        characters.Add(character);
    }
    
    public IEnumerator<Characters> GetEnumerator()
    {
        foreach (var c in characters)
            yield return c;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
    
    public IEnumerable<Characters> GetAliveCharacters()
    {
        foreach (var c in characters)
        {
            if (c.IsAlive)
                yield return c;
        }
    }
    
    public IEnumerable<Characters> GetLowHP(int hpThreshold)
    {
        foreach (var c in characters)
        {
            if (c.HP < hpThreshold)
                yield return c;
        }
    }
    
}