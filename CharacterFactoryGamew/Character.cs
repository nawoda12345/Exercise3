public abstract class Character
{
    public string Name { get; protected set; }
    public int Health { get; protected set; }
    public int Strength { get; protected set; }
    public int Magic { get; protected set; }

    public IWeapon Weapon { get; set; }
    public IArmor Armor { get; set; }

    public abstract string Race { get; }
    public abstract CharacterType CharacterType { get; }

    public virtual void DisplayFullStats()
    {
        Console.WriteLine($"=== {Weapon?.Name} {Race} ===");
        Console.WriteLine($"Name: {Name}");
        Console.WriteLine($"Race: {Race}");
        Console.WriteLine($"Health: {Health}, Strength: {Strength}, Magic: {Magic}");
        Console.WriteLine($"Weapon: {Weapon?.Name} (Damage: {Weapon?.Damage}) - \"{Weapon?.Attack()}\"");
        Console.WriteLine($"Armor: {Armor?.Name} (Defense: {Armor?.Defense}) - \"{Armor?.Defend()}\"");
        Console.WriteLine();
    }
}
