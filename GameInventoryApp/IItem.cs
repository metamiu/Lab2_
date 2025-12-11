using System;

namespace GameInventoryApp
{
    public interface IItem
    {
        int Id { get; }
        string Name { get; }
        ItemType Type { get; }
        int Level { get; }

        string GetInfo();
    }
}
