using System;

namespace GameInventoryApp
{
    public class Weapon : Item
    {
        public int Damage { get; set; }

        public Weapon(int id, string name, int damage, IUpgradeStrategy upgradeStrategy)
            : base(id, name, ItemType.Weapon, upgradeStrategy)
        {
            Damage = damage;
        }

        public override string GetInfo()
        {
            return "Оружие: " + Name + ", урон: " + Damage + ", уровень: " + Level;
        }
    }
}
