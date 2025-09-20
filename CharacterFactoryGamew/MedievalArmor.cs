public class ChainMail : IArmor
{
    public string Name => "Chain Mail";
    public int Defense => 15;
    public string Defend() => "Blocks with interlocked rings";
}

public class LeatherArmor : IArmor
{
    public string Name => "Leather Armor";
    public int Defense => 10;
    public string Defend() => "Absorbs light impact";
}

public class IronPlate : IArmor
{
    public string Name => "Iron Plate";
    public int Defense => 20;
    public string Defend() => "Deflects heavy attacks";
}
