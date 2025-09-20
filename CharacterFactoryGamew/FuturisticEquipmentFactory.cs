[Theme("futuristic")]
public class FuturisticEquipmentFactory : IEquipmentFactory
{
    public IWeapon CreateWeapon(CharacterType type)
    {
        return type switch
        {
            CharacterType.Human => new LaserSword(),
            CharacterType.Elf => new PlasmaRifle(),
            CharacterType.Orc => new EnergyMace(),
            _ => throw new ArgumentException("Invalid character type")
        };
    }

    public IArmor CreateArmor(CharacterType type)
    {
        return type switch
        {
            CharacterType.Human => new EnergyShield(),
            CharacterType.Elf => new NanoSuit(),
            CharacterType.Orc => new PowerArmor(),
            _ => throw new ArgumentException("Invalid character type")
        };
    }
}
