public class MedievalSword : IWeapon
{
    public string Name => "Medieval Sword";
    public int Damage => 25;
    public string Attack() => "Slashes with steel blade";
}

public class MedievalBow : IWeapon
{
    public string Name => "Medieval Bow";
    public int Damage => 20;
    public string Attack() => "Shoots an arrow";
}

public class MedievalClub : IWeapon
{
    public string Name => "Medieval Club";
    public int Damage => 30;
    public string Attack() => "Smashes with brute force";
}
