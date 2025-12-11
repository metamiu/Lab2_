using System;

namespace GameInventoryApp
{
    public interface IUpgradeStrategy
    {
        void Upgrade(Item item);
    }
}
