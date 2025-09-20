public class HumanFactory : EquippedCharacterFactory
{
    public HumanFactory(IEquipmentFactory equipmentFactory) : base(equipmentFactory) { }

    public override Character CreateCharacter(string name)
    {
        var human = new Human(name);
        EquipCharacter(human);
        return human;
    }
}
