namespace week10CS401;
using System.Collections;

public class EventLog : IEnumerable<GameEvent>
{
    private List<GameEvent> events = new List<GameEvent>();

    public void Add(GameEvent g)
    {
        events.Add(g);
    }

    public IEnumerator<GameEvent> GetEnumerator()
    {
        foreach (var g in events.OrderBy(g => g.Turn))
            yield return g;
    }

    IEnumerator IEnumerable.GetEnumerator()
    {
        return GetEnumerator();
    }
    
    public IEnumerable<GameEvent> GetLastEvents(int count)
    {
        foreach (var g in events.TakeLast(count))
            yield return g;
    }
   
}