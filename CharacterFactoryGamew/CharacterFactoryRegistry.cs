public class CharacterFactoryRegistry
{
    private readonly Dictionary<string, CharacterFactory> _factories = new();

    public void RegisterFactory(string type, CharacterFactory factory)
    {
        _factories[type.ToLower()] = factory;
    }

    public Character CreateCharacter(string type, string name)
    {
        if (!_factories.TryGetValue(type.ToLower(), out var factory))
        {
            throw new ArgumentException($"Character type '{type}' is not registered.");
        }

        return factory.CreateCharacter(name);
    }
}
