[Theme("cyberpunk")]
public class CyberpunkEquipmentFactory : IEquipmentFactory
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
            CharacterType.Human => new NanoSuit(),
            CharacterType.Elf => new NanoSuit(),
            CharacterType.Orc => new PowerArmor(),
            _ => throw new ArgumentException("Invalid character type")
        };
    }
}
