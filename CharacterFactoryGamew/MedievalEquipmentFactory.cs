[Theme("medieval")]
public class MedievalEquipmentFactory : IEquipmentFactory
{
    public IWeapon CreateWeapon(CharacterType type)
    {
        return type switch
        {
            CharacterType.Human => new MedievalSword(),
            CharacterType.Elf => new MedievalBow(),
            CharacterType.Orc => new MedievalClub(),
            _ => throw new ArgumentException("Invalid character type")
        };
    }

    public IArmor CreateArmor(CharacterType type)
    {
        return type switch
        {
            CharacterType.Human => new ChainMail(),
            CharacterType.Elf => new LeatherArmor(),
            CharacterType.Orc => new IronPlate(),
            _ => throw new ArgumentException("Invalid character type")
        };
    }
}
