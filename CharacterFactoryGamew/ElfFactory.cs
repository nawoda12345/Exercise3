public class ElfFactory : EquippedCharacterFactory
{
    public ElfFactory(IEquipmentFactory equipmentFactory) : base(equipmentFactory) { }

    public override Character CreateCharacter(string name)
    {
        var elf = new Elf(name);
        EquipCharacter(elf);
        return elf;
    }
}
