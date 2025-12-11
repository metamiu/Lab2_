using System;

namespace GameInventoryApp
{
    class Program
    {
        static void PrintInventory(Inventory inventory, string title)
        {
            Console.WriteLine();
            Console.WriteLine("-" + title);
            Console.WriteLine(inventory.GetInventoryInfo());
            Console.WriteLine("---------------------");
            Console.WriteLine();
        }

        static void Main(string[] args)
        {
            Inventory inventory = new Inventory();
            WeaponBuilder builder = new WeaponBuilder();

            // добавление разных типов предметлв

            Weapon sword = builder
                .SetId(1)
                .SetName("Меч новичка")
                .SetDamage(10)
                .Build();

            Weapon axe = builder
                .SetId(2)
                .SetName("Топор")
                .SetDamage(15)
                .Build();

            Armor armor = new Armor(3, "Алмазная броня", 5, new ArmorUpgradeStrategy());
            Potion potion = new Potion(4, "Малое зелье лечения", 20);
            QuestItem questItem = new QuestItem(5, "Амулет древних орков", "Нужен для открытия портала в мир кубов");

            inventory.AddItem(sword);      
            inventory.AddItem(axe);        
            inventory.AddItem(armor);      
            inventory.AddItem(potion);     
            inventory.AddItem(questItem);  

            PrintInventory(inventory, "После добавления разных типов предметов");

            // уникальные свойства

            Console.WriteLine("У меча урон: " + sword.Damage);
            Console.WriteLine("У брони защита: " + armor.Defense);

            // экипировка

            inventory.EquipWeapon(1);  
            inventory.EquipArmor(3);   

            PrintInventory(inventory, "После экипировки меча и брони");

            inventory.UsePotion(4);

            PrintInventory(inventory, "После использования зельяп");

            // комбинирование и улучшение предметов

            Console.WriteLine("У меча до улучшения: урон = " + sword.Damage + ", уровень = " + sword.Level);

            
            inventory.UpgradeItem(1);

            Console.WriteLine("У меча после улучшения: урон = " + sword.Damage + ", уровень = " + sword.Level);

            // комбинирование оружия
            Console.WriteLine();
            Console.WriteLine("Комбинируем меч и топор ...");
            inventory.CombineWeapons(1, 2);

            PrintInventory(inventory, "После комбинирования оружия");

            Console.WriteLine("Нажмите Enter для выхода...");
            Console.ReadLine();
        }
    }
}
