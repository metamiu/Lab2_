using System;

namespace GameInventoryApp
{
    public class WeaponBuilder
    {
        private int id;
        private string name;
        private int damage;
        private IUpgradeStrategy upgradeStrategy;

        public WeaponBuilder()
        {
            id = 0;
            name = "";
            damage = 0;
            upgradeStrategy = new WeaponUpgradeStrategy();
        }

        public WeaponBuilder SetId(int value)
        {
            id = value;
            return this;
        }

        public WeaponBuilder SetName(string value)
        {
            name = value;
            return this;
        }

        public WeaponBuilder SetDamage(int value)
        {
            damage = value;
            return this;
        }

        public WeaponBuilder SetUpgradeStrategy(IUpgradeStrategy strategy)
        {
            upgradeStrategy = strategy;
            return this;
        }

        public Weapon Build()
        {
            if (name == null)
            {
                name = "";
            }

            return new Weapon(id, name, damage, upgradeStrategy);
        }
    }
}
