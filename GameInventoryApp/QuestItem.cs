using System;

namespace GameInventoryApp
{
    public class QuestItem : Item
    {
        public string Description { get; private set; }

        public QuestItem(int id, string name, string description)
            : base(id, name, ItemType.Quest, null)
        {
            Description = description;
        }

        public override string GetInfo()
        {
            return "Квестовый предмет: " + Name + ", описание: " + Description;
        }
    }
}
