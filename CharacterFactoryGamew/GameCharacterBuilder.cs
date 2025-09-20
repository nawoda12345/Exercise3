// public class GameCharacterBuilder
// {
//     private readonly Dictionary<string, IEquipmentFactory> _themeFactories;

//     public GameCharacterBuilder()
//     {
//         _themeFactories = new Dictionary<string, IEquipmentFactory>(StringComparer.OrdinalIgnoreCase)
//         {
//             { "medieval", new MedievalEquipmentFactory() },
//             { "futuristic", new FuturisticEquipmentFactory() }
//         };
//     }

//     public Character CreateCharacter(string race, string name, string theme)
//     {
//         if (!_themeFactories.TryGetValue(theme, out var equipmentFactory))
//         {
//             throw new ArgumentException($"Theme '{theme}' is not supported.");
//         }

//         CharacterFactory factory = race.ToLower() switch
//         {
//             "human" => new HumanFactory(equipmentFactory),
//             "elf" => new ElfFactory(equipmentFactory),
//             "orc" => new OrcFactory(equipmentFactory),
//             _ => throw new ArgumentException($"Race '{race}' is not supported.")
//         };

//         return factory.CreateCharacter(name);
//     }
// }


using System.Reflection;

public class GameCharacterBuilder
{
    private readonly Dictionary<string, IEquipmentFactory> _themeFactories;

    public GameCharacterBuilder()
    {
        _themeFactories = LoadThemesDynamically();
    }

    private Dictionary<string, IEquipmentFactory> LoadThemesDynamically()
    {
        var factories = new Dictionary<string, IEquipmentFactory>(StringComparer.OrdinalIgnoreCase);

        var equipmentFactoryType = typeof(IEquipmentFactory);
        var themeAttrType = typeof(ThemeAttribute);

        var factoryTypes = Assembly.GetExecutingAssembly()
            .GetTypes()
            .Where(t => equipmentFactoryType.IsAssignableFrom(t) && !t.IsInterface && !t.IsAbstract)
            .Where(t => t.GetCustomAttribute<ThemeAttribute>() != null);

        foreach (var type in factoryTypes)
        {
            var attr = type.GetCustomAttribute<ThemeAttribute>();
            if (attr != null)
            {
                var instance = (IEquipmentFactory)Activator.CreateInstance(type)!;
                factories[attr.Name.ToLower()] = instance;
            }
        }

        return factories;
    }

    public Character CreateCharacter(string race, string name, string theme)
    {
        if (!_themeFactories.TryGetValue(theme.ToLower(), out var equipmentFactory))
        {
            throw new ArgumentException($"Theme '{theme}' is not supported.");
        }

        CharacterFactory factory = race.ToLower() switch
        {
            "human" => new HumanFactory(equipmentFactory),
            "elf" => new ElfFactory(equipmentFactory),
            "orc" => new OrcFactory(equipmentFactory),
            _ => throw new ArgumentException($"Race '{race}' is not supported.")
        };

        return factory.CreateCharacter(name);
    }
}
