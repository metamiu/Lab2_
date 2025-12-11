using System;
using System.Collections.Generic;

namespace GameInventoryApp
{
    public class Inventory
    {
        private List<Item> items = new List<Item>();

        private Weapon equippedWeapon;
        private Armor equippedArmor;

        public Weapon EquippedWeapon
        {
            get { return equippedWeapon; }
        }

        public Armor EquippedArmor
        {
            get { return equippedArmor; }
        }
        
        public void AddItem(Item item)
        {
            if (item != null)
            {
                items.Add(item);
            }
        }

        public bool RemoveItemById(int id)
        {
            Item item = FindItemById(id);
            if (item == null)
            {
                return false;
            }

            if (item == equippedWeapon)
            {
                equippedWeapon = null;
            }

            if (item == equippedArmor)
            {
                equippedArmor = null;
            }

            return items.Remove(item);
        }

        public Item FindItemById(int id)
        {
            foreach (Item el in items)
            {
                if (el.Id == id)
                {
                    return el;
                }
            }

            return null;
        }

        public List<Item> GetAllItems()
        {
            return new List<Item>(items);
        }

        public bool EquipWeapon(int id)
        {
            Item item = FindItemById(id);
            if (item == null)
            {
                return false;
            }

            Weapon weapon = item as Weapon;
            if (weapon == null)
            {
                return false;
            }

            equippedWeapon = weapon;
            return true;
        }

        public bool EquipArmor(int id)
        {
            Item item = FindItemById(id);
            if (item == null)
            {
                return false;
            }

            Armor armor = item as Armor;
            if (armor == null)
            {
                return false;
            }

            equippedArmor = armor;
            return true;
        }

        public bool UsePotion(int id)
        {
            Item item = FindItemById(id);
            if (item == null)
            {
                return false;
            }

            Potion potion = item as Potion;
            if (potion == null)
            {
                return false;
            }

            potion.Use();
            RemoveItemById(id);
            return true;
        }

        public bool UpgradeItem(int id)
        {
            Item item = FindItemById(id);
            if (item == null)
            {
                return false;
            }

            item.Upgrade();
            return true;
        }


        public bool CombineWeapons(int firstId, int secondId)
        {
            if (firstId == secondId)
            {
                return false;
            }

            Item firstItem = FindItemById(firstId);
            Item secondItem = FindItemById(secondId);

            if (firstItem == null || secondItem == null)
            {
                return false;
            }

            Weapon firstWeapon = firstItem as Weapon;
            Weapon secondWeapon = secondItem as Weapon;

            if (firstWeapon == null || secondWeapon == null)
            {
                return false;
            }

            firstWeapon.Damage = firstWeapon.Damage + secondWeapon.Damage / 2;
            firstWeapon.Level = firstWeapon.Level + 1;

            RemoveItemById(secondId);
            return true;
        }

        public string GetInventoryInfo()
        {
            if (items.Count == 0)
            {
                return "Инвентарь пуст";
            }

            string result = "Инвентарь:\n";
            foreach (Item el in items)
            {
                result = result + el.GetInfo() + "\n";
            }

            string weaponInfo;
            if (equippedWeapon != null)
            {
                weaponInfo = equippedWeapon.Name;
            }
            else
            {
                weaponInfo = "нет";
            }

            string armorInfo;
            if (equippedArmor != null)
            {
                armorInfo = equippedArmor.Name;
            }
            else
            {
                armorInfo = "нет";
            }


            result = result + "Экипировано оружие: " + weaponInfo + "\n";
            result = result + "Экипирована броня: " + armorInfo;

            return result;
        }
    }
}
