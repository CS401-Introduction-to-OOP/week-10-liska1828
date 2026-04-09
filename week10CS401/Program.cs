namespace week10CS401;
class Program
{
    static void Main()
    {
        Party party = new Party();
        EventLog log = new EventLog();
        
        party.Add(new Characters("Lisa", "Mage", 5, 80, 100, true));
        party.Add(new Characters("Anna", "Warrior", 7, 120, 50, true));
        party.Add(new Characters("Masha", "Rogue", 4, 30, 200, false));

        log.Add(new GameEvent(1, "Battle started", "Info", 0));
        log.Add(new GameEvent(2, "Lisa took damage", "Combat", -20));
        log.Add(new GameEvent(3, "Masha died", "Death", -100));

        while (true)
        {
            Console.WriteLine("\n1 - Show all characters");
            Console.WriteLine("2 - Show alive characters");
            Console.WriteLine("3 - Show low HP");
            Console.WriteLine("4 - LINQ queries");
            Console.WriteLine("5 - Show events");
            Console.WriteLine("67 - Exit");

            var choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    foreach (var c in party)
                        Console.WriteLine(c);
                    break;

                case "2":
                    foreach (var c in party.GetAliveCharacters())
                        Console.WriteLine(c);
                    break;

                case "3":
                    foreach (var c in party.GetLowHP(50))
                        Console.WriteLine(c);
                    break;

                case "4":
                    RunLINQ(party);
                    break;

                case "5":
                    foreach (var e in log)
                        Console.WriteLine(e);
                    break;

                case "67":
                    return;
            }
        }
    }

    static void RunLINQ(Party party)
    {
        Console.WriteLine("\n /// LINQ ///");
        
        var highLevel = party.Where(c => c.Level > 5);
        var sortedByHP = party.OrderBy(c => c.HP);
        var names = party.Select(c => c.Name);
        var richest = party.OrderByDescending(c => c.Gold).First();
        var wounded = party.Count(c => c.HP < 50);

        Console.WriteLine("high level:");
        foreach (var c in highLevel)
            Console.WriteLine(c);

        Console.WriteLine("\nsorted by HP:");
        foreach (var c in sortedByHP)
            Console.WriteLine(c);

        Console.WriteLine("\nnames:");
        foreach (var n in names)
            Console.WriteLine(n);

        Console.WriteLine($"\nrichest: {richest}");
        Console.WriteLine($"wounded count: {wounded}");
    }
}