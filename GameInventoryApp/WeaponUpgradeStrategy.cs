using System;

namespace GameInventoryApp
{
    public class WeaponUpgradeStrategy : IUpgradeStrategy
    {
        public void Upgrade(Item item)
        {
            Weapon weapon = item as Weapon;
            if (weapon == null)
            {
                return;
            }

        
            weapon.Damage = weapon.Damage + 5;
            weapon.Level = weapon.Level + 1;
        }
    }
}
