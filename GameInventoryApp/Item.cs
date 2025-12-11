using System;

namespace GameInventoryApp
{
    public abstract class Item : IItem
    {
        public int Id { get; private set; }
        public string Name { get; private set; }
        public ItemType Type { get; protected set; }

        public int Level { get; set; }

        private IUpgradeStrategy upgradeStrategy;

        protected Item(int id, string name, ItemType type, IUpgradeStrategy upgradeStrategy)
        {
            Id = id;
            Name = name;
            Type = type;
            Level = 1;
            this.upgradeStrategy = upgradeStrategy;
        }

        public void SetUpgradeStrategy(IUpgradeStrategy strategy)
        {
            upgradeStrategy = strategy;
        }

        public void Upgrade()
        {
            if (upgradeStrategy != null)
            {
                upgradeStrategy.Upgrade(this);
            }
        }

        public abstract string GetInfo();
    }
}
