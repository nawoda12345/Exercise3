public class OrcFactory : EquippedCharacterFactory
{
    public OrcFactory(IEquipmentFactory equipmentFactory) : base(equipmentFactory) { }

    public override Character CreateCharacter(string name)
    {
        var orc = new Orc(name);
        EquipCharacter(orc);
        return orc;
    }
}
