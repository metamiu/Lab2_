using System;

namespace GameInventoryApp
{
    public class Potion : Item
    {
        public int HealAmount { get; private set; }
        public bool IsUsed { get; private set; }

        public Potion(int id, string name, int healAmount)
            : base(id, name, ItemType.Potion, null)
        {
            HealAmount = healAmount;
            IsUsed = false;
        }

        public void Use()
        {
            if (!IsUsed)
            {
                IsUsed = true;
            }
        }

        public override string GetInfo()
        {
            string status;
            if (IsUsed)
            {
                status = "использовано";
            }
            else
            {
                status = "не использовано";
            }
            return "Зелье: " + Name + ", лечение: " + HealAmount + ", " + status;
        }
    }
}
