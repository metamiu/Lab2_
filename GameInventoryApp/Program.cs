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

            // 1. ИГРОК МОЖЕТ ДОБАВЛЯТЬ РАЗНЫЕ ТИПЫ ПРЕДМЕТОВ

            Weapon sword = builder
                .SetId(1)
                .SetName("Меч новичка")
                .SetDamage(10)
                .Build();

            Weapon axe = builder
                .SetId(2)
                .SetName("Топор рубаки")
                .SetDamage(15)
                .Build();

            Armor armor = new Armor(3, "Кожаная броня", 5, new ArmorUpgradeStrategy());
            Potion potion = new Potion(4, "Малое зелье лечения", 20);
            QuestItem questItem = new QuestItem(5, "Амулет древних", "Нужен для открытия портала");

            inventory.AddItem(sword);      // оружие
            inventory.AddItem(axe);        // ещё оружие
            inventory.AddItem(armor);      // броня
            inventory.AddItem(potion);     // зелье
            inventory.AddItem(questItem);  // квестовый предмет

            PrintInventory(inventory, "После добавления разных типов предметов");

            // 2. УЧЁТ УНИКАЛЬНЫХ СВОЙСТВ (урон, защита и т.п.)

            Console.WriteLine("У меча урон: " + sword.Damage);
            Console.WriteLine("У брони защита: " + armor.Defense);

            // 3. ЭКИПИРОВКА И ИСПОЛЬЗОВАНИЕ ПРЕДМЕТОВ

            inventory.EquipWeapon(1);  // экипируем меч
            inventory.EquipArmor(3);   // экипируем броню

            PrintInventory(inventory, "После экипировки меча и брони");

            // Используем зелье – оно должно пропасть из инвентаря
            inventory.UsePotion(4);

            PrintInventory(inventory, "После использования зелья (должно исчезнуть)");

            // 4. КОМБИНИРОВАНИЕ И УЛУЧШЕНИЕ ПРЕДМЕТОВ

            Console.WriteLine("У меча ДО улучшения: урон = " + sword.Damage + ", уровень = " + sword.Level);

            // Улучшаем меч через стратегию
            inventory.UpgradeItem(1);

            Console.WriteLine("У меча ПОСЛЕ улучшения: урон = " + sword.Damage + ", уровень = " + sword.Level);

            // Комбинируем меч и топор – топор должен исчезнуть,
            // а меч стать ещё сильнее
            Console.WriteLine();
            Console.WriteLine("Комбинируем меч (id=1) и топор (id=2)...");
            inventory.CombineWeapons(1, 2);

            PrintInventory(inventory, "После комбинирования оружия (топор исчез, меч усилился)");

            Console.WriteLine("Нажмите Enter для выхода...");
            Console.ReadLine();
        }
    }
}
