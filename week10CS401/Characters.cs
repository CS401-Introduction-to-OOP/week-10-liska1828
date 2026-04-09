namespace week10CS401;

public class Characters
{
    public string Name { get; set; }
    public string Role { get; set; }
    public int Level { get; set; }
    public int HP { get; set; }
    public int Gold { get; set; }
    public bool IsAlive { get; set; }

    public Characters(string name, string role, int level, int hp, int gold, bool isAlive)
    {
        name = Name;
        Role = role;
        Level = level;
        HP = hp;
        Gold = gold;
        IsAlive = isAlive;
    }
    
    public override string ToString()
    {
        return $"{Name} ({Role}) - LVL: {Level} - HP: {HP} - Gold: {Gold} - Alive: {IsAlive}";
    }
  
}