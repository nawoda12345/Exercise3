public class LaserSword : IWeapon
{
    public string Name => "Laser Sword";
    public int Damage => 35;
    public string Attack() => "Slices with plasma beam";
}

public class PlasmaRifle : IWeapon
{
    public string Name => "Plasma Rifle";
    public int Damage => 30;
    public string Attack() => "Fires concentrated plasma burst";
}

public class EnergyMace : IWeapon
{
    public string Name => "Energy Mace";
    public int Damage => 40;
    public string Attack() => "Crashes with energy pulse";
}
