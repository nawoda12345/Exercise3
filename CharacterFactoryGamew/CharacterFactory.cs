public abstract class CharacterFactory
{
    public abstract Character CreateCharacter(string name);

    public virtual void DisplayCharacter(Character character)
    {
        character.DisplayFullStats();
    }
}
