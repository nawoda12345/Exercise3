public class Human : Character
{
    public Human(string name)
    {
        Name = name;
        Health = 100;
        Strength = 80;
        Magic = 60;
    }

    public override string Race => "Human";
    public override CharacterType CharacterType => CharacterType.Human;
}
