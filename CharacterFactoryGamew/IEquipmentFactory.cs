public interface IEquipmentFactory
{
    IWeapon CreateWeapon(CharacterType type);
    IArmor CreateArmor(CharacterType type);
}
