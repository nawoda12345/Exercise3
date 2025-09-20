public class EnergyShield : IArmor
{
    public string Name => "Energy Shield";
    public int Defense => 18;
    public string Defend() => "Absorbs energy impact";
}

public class NanoSuit : IArmor
{
    public string Name => "Nano Suit";
    public int Defense => 20;
    public string Defend() => "Adapts to incoming damage";
}

public class PowerArmor : IArmor
{
    public string Name => "Power Armor";
    public int Defense => 25;
    public string Defend() => "Negates kinetic force";
}
