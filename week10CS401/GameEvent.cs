namespace week10CS401;

public class GameEvent
{
    public int Turn { get; set; }
    public string Description { get; set; }
    public string Type { get; set; }
    public int HPChange { get; set; }

    public GameEvent(int turn, string description, string type, int hpChange)
    {
        Turn = turn;
        Description = description;
        Type = type;
        HPChange = hpChange;
    }

    public override string ToString()
    {
        return $"Turn {Turn}: {Description} ({Type}) HP change: {HPChange}";
    }
}