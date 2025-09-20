public interface IWeapon
{
    string Name { get; }
    int Damage { get; }
    string Attack();
}
