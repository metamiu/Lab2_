using System;

namespace GameInventoryApp
{
    public class ArmorUpgradeStrategy : IUpgradeStrategy
    {
        public void Upgrade(Item item)
        {
            Armor armor = item as Armor;
            if (armor == null)
            {
                return;
            }

            armor.Defense = armor.Defense + 3;
            armor.Level = armor.Level + 1;
        }
    }
}
