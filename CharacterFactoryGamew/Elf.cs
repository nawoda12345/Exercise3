public class Elf : Character
{
    public Elf(string name)
    {
        Name = name;
        Health = 80;
        Strength = 60;
        Magic = 100;
    }

    public override string Race => "Elf";
    public override CharacterType CharacterType => CharacterType.Elf;
}
