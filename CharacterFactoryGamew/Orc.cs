public class Orc : Character
{
    public Orc(string name)
    {
        Name = name;
        Health = 120;
        Strength = 100;
        Magic = 40;
    }

    public override string Race => "Orc";
    public override CharacterType CharacterType => CharacterType.Orc;
}
