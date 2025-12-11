using System;

namespace GameInventoryApp
{
    public class Armor : Item
    {
        public int Defense { get; set; }

        public Armor(int id, string name, int defense, IUpgradeStrategy upgradeStrategy)
            : base(id, name, ItemType.Armor, upgradeStrategy)
        {
            Defense = defense;
        }

        public override string GetInfo()
        {
            return "Броня: " + Name + ", защита: " + Defense + ", уровень: " + Level;
        }
    }
}
