[AttributeUsage(AttributeTargets.Class)]
public class ThemeAttribute : Attribute
{
    public string Name { get; }

    public ThemeAttribute(string name)
    {
        Name = name;
    }
}
