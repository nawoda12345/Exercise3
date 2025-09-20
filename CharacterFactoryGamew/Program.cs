// class Program
// {
//     static void Main()
//     {
//         // Individual factory usage
//         CharacterFactory humanFactory = new HumanFactory();
//         Character aragorn = humanFactory.CreateCharacter("Aragorn");
//         humanFactory.DisplayCharacter(aragorn);

//         CharacterFactory elfFactory = new ElfFactory();
//         Character legolas = elfFactory.CreateCharacter("Legolas");
//         elfFactory.DisplayCharacter(legolas);

//         CharacterFactory orcFactory = new OrcFactory();
//         Character azog = orcFactory.CreateCharacter("Azog");
//         orcFactory.DisplayCharacter(azog);

//         // Factory registry
//         var registry = new CharacterFactoryRegistry();
//         registry.RegisterFactory("human", new HumanFactory());
//         registry.RegisterFactory("elf", new ElfFactory());
//         registry.RegisterFactory("orc", new OrcFactory());

//         try
//         {
//             var boromir = registry.CreateCharacter("Human", "Boromir");
//             boromir.DisplayStats();

//             var tauriel = registry.CreateCharacter("Elf", "Tauriel");
//             tauriel.DisplayStats();

//             // Uncomment to test exception
//             // var goblin = registry.CreateCharacter("Goblin", "Snaga");
//         }
//         catch (Exception ex)
//         {
//             Console.WriteLine($"[ERROR] {ex.Message}");
//         }
//     }
// }
class Program
{
    static void Main()
    {
        var builder = new GameCharacterBuilder();

        var cyberCharacter = builder.CreateCharacter("human", "BladeRunner", "cyberpunk");
        cyberCharacter.DisplayFullStats();

        var characters = new List<Character>
        {
            builder.CreateCharacter("human", "Sir Lancelot", "medieval"),
            builder.CreateCharacter("elf", "Zara-X1", "futuristic"),
            builder.CreateCharacter("orc", "Grug", "medieval"),
            builder.CreateCharacter("human", "Neo-Paladin", "futuristic"),
            builder.CreateCharacter("elf", "Elven Archer", "medieval"),
            builder.CreateCharacter("orc", "Zork-9000", "futuristic")
        };

        foreach (var character in characters)
        {
            character.DisplayFullStats();
        }
    }
}