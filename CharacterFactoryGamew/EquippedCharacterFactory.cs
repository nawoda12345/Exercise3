public abstract class EquippedCharacterFactory : CharacterFactory
{
    protected readonly IEquipmentFactory EquipmentFactory;

    protected EquippedCharacterFactory(IEquipmentFactory equipmentFactory)
    {
        EquipmentFactory = equipmentFactory;
    }

    protected void EquipCharacter(Character character)
    {
        character.Weapon = EquipmentFactory.CreateWeapon(character.CharacterType);
        character.Armor = EquipmentFactory.CreateArmor(character.CharacterType);
    }
}
