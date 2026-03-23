using System;

public class Character
{
    public string Name { get; set; }
    public string ClassName { get; set; }
    public int Strength { get; set; }
    public int Intelligence { get; set; }
    public int Dexterity { get; set; }

    public void PrintSheet()
    {
        Console.WriteLine($"--- {Name} The {ClassName} ---");
        Console.WriteLine($"STR: {Strength} | INT: {Intelligence} | DEX: {Dexterity}\n");
    }
}