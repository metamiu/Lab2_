using Microsoft.VisualStudio.TestTools.UnitTesting;
using GameInventoryApp;

namespace GameInventoryApp.Tests
{
    [TestClass]
    public class InventoryTests
    {
        [TestMethod]
        public void AddItem_ThenFindItemById_ReturnsSameItem()
        {
            Inventory inventory = new Inventory();
            Weapon weapon = new Weapon(1, "Меч", 10, new WeaponUpgradeStrategy());

            inventory.AddItem(weapon);
            Item found = inventory.FindItemById(1);

            Assert.IsNotNull(found);
            Assert.AreEqual("Меч", found.Name);
            Assert.AreEqual(ItemType.Weapon, found.Type);
        }

        [TestMethod]
        public void GetAllItems_ReturnsCopyOfList()
        {
            Inventory inventory = new Inventory();
            Weapon weapon = new Weapon(1, "Меч", 10, new WeaponUpgradeStrategy());

            inventory.AddItem(weapon);

            var items1 = inventory.GetAllItems();
            var items2 = inventory.GetAllItems();

            // Списки разные по ссылке
            Assert.AreNotSame(items1, items2);
            // Но содержимое одинаковое
            Assert.AreEqual(1, items1.Count);
            Assert.AreEqual(1, items2.Count);
            Assert.AreEqual(weapon, items1[0]);
            Assert.AreEqual(weapon, items2[0]);
        }

        [TestMethod]
        public void EquipWeapon_ValidId_SetsEquippedWeapon()
        {
            Inventory inventory = new Inventory();
            Weapon weapon = new Weapon(1, "Меч", 10, new WeaponUpgradeStrategy());
            Armor armor = new Armor(2, "Броня", 5, new ArmorUpgradeStrategy());

            inventory.AddItem(weapon);
            inventory.AddItem(armor);

            bool result = inventory.EquipWeapon(1);

            Assert.IsTrue(result);
            Assert.IsNotNull(inventory.EquippedWeapon);
            Assert.AreEqual(weapon, inventory.EquippedWeapon);
        }

        [TestMethod]
        public void EquipWeapon_InvalidId_ReturnsFalseAndNoChange()
        {
            Inventory inventory = new Inventory();
            Weapon weapon = new Weapon(1, "Меч", 10, new WeaponUpgradeStrategy());

            inventory.AddItem(weapon);

            bool result = inventory.EquipWeapon(5);

            Assert.IsFalse(result);
            Assert.IsNull(inventory.EquippedWeapon);
        }

        [TestMethod]
        public void EquipArmor_ValidId_SetsEquippedArmor()
        {
            Inventory inventory = new Inventory();
            Armor armor = new Armor(2, "Кожаная броня", 5, new ArmorUpgradeStrategy());

            inventory.AddItem(armor);

            bool result = inventory.EquipArmor(2);

            Assert.IsTrue(result);
            Assert.IsNotNull(inventory.EquippedArmor);
            Assert.AreEqual(armor, inventory.EquippedArmor);
        }

        [TestMethod]
        public void RemoveItemById_RemovesEquippedWeapon()
        {
            Inventory inventory = new Inventory();
            Weapon weapon = new Weapon(1, "Меч", 10, new WeaponUpgradeStrategy());

            inventory.AddItem(weapon);
            inventory.EquipWeapon(1);

            bool removed = inventory.RemoveItemById(1);

            Assert.IsTrue(removed);
            Assert.IsNull(inventory.EquippedWeapon);
            Assert.IsNull(inventory.FindItemById(1));
        }

        [TestMethod]
        public void UsePotion_RemovesPotionFromInventory_AndMarksAsUsed()
        {
            Inventory inventory = new Inventory();
            Potion potion = new Potion(1, "Малое зелье", 20);

            inventory.AddItem(potion);

            bool used = inventory.UsePotion(1);

            Assert.IsTrue(used);
            Item found = inventory.FindItemById(1);
            Assert.IsNull(found);
            Assert.IsTrue(potion.IsUsed);
        }

        [TestMethod]
        public void UsePotion_WrongItemType_ReturnsFalse()
        {
            Inventory inventory = new Inventory();
            Weapon weapon = new Weapon(1, "Меч", 10, new WeaponUpgradeStrategy());

            inventory.AddItem(weapon);

            bool used = inventory.UsePotion(1);

            Assert.IsFalse(used);
            Assert.IsNotNull(inventory.FindItemById(1));
        }

        [TestMethod]
        public void UpgradeItem_Weapon_UsesWeaponUpgradeStrategy()
        {
            Inventory inventory = new Inventory();
            Weapon weapon = new Weapon(1, "Меч", 10, new WeaponUpgradeStrategy());

            inventory.AddItem(weapon);

            int damageBefore = weapon.Damage;
            int levelBefore = weapon.Level;

            bool result = inventory.UpgradeItem(1);

            Assert.IsTrue(result);
            Assert.IsTrue(weapon.Damage > damageBefore);
            Assert.AreEqual(levelBefore + 1, weapon.Level);
        }

        [TestMethod]
        public void UpgradeItem_Armor_UsesArmorUpgradeStrategy()
        {
            Inventory inventory = new Inventory();
            Armor armor = new Armor(1, "Кожаная броня", 5, new ArmorUpgradeStrategy());

            inventory.AddItem(armor);

            int defenseBefore = armor.Defense;
            int levelBefore = armor.Level;

            bool result = inventory.UpgradeItem(1);

            Assert.IsTrue(result);
            Assert.IsTrue(armor.Defense > defenseBefore);
            Assert.AreEqual(levelBefore + 1, armor.Level);
        }

        [TestMethod]
        public void CombineWeapons_MakesFirstStronger_RemovesSecond()
        {
            Inventory inventory = new Inventory();
            Weapon first = new Weapon(1, "Меч", 10, new WeaponUpgradeStrategy());
            Weapon second = new Weapon(2, "Топор", 14, new WeaponUpgradeStrategy());

            inventory.AddItem(first);
            inventory.AddItem(second);

            int damageBefore = first.Damage;
            int levelBefore = first.Level;

            bool result = inventory.CombineWeapons(1, 2);

            Assert.IsTrue(result);
            Assert.IsNull(inventory.FindItemById(2));
            Assert.IsTrue(first.Damage > damageBefore);
            Assert.AreEqual(levelBefore + 1, first.Level);
        }

        [TestMethod]
        public void CombineWeapons_SameId_ReturnsFalse()
        {
            Inventory inventory = new Inventory();
            Weapon first = new Weapon(1, "Меч", 10, new WeaponUpgradeStrategy());

            inventory.AddItem(first);

            bool result = inventory.CombineWeapons(1, 1);

            Assert.IsFalse(result);
            Assert.IsNotNull(inventory.FindItemById(1));
        }

        [TestMethod]
        public void GetInventoryInfo_EmptyInventory_ReturnsEmptyMessage()
        {
            Inventory inventory = new Inventory();

            string info = inventory.GetInventoryInfo();

            Assert.AreEqual("Инвентарь пуст", info);
        }

        [TestMethod]
        public void GetInventoryInfo_WithItemsAndEquip_ShowsEquippedNames()
        {
            Inventory inventory = new Inventory();
            Weapon weapon = new Weapon(1, "Меч", 10, new WeaponUpgradeStrategy());
            Armor armor = new Armor(2, "Броня", 5, new ArmorUpgradeStrategy());

            inventory.AddItem(weapon);
            inventory.AddItem(armor);

            inventory.EquipWeapon(1);
            inventory.EquipArmor(2);

            string info = inventory.GetInventoryInfo();

            // Проверяем, что в строке есть имена экипированных предметов
            Assert.IsTrue(info.Contains("Меч"));
            Assert.IsTrue(info.Contains("Броня"));
            Assert.IsTrue(info.Contains("Экипировано оружие"));
            Assert.IsTrue(info.Contains("Экипирована броня"));
        }
    }

    [TestClass]
    public class BuilderAndItemsTests
    {
        [TestMethod]
        public void WeaponBuilder_CreatesWeaponWithGivenValues()
        {
            WeaponBuilder builder = new WeaponBuilder();

            Weapon weapon = builder
                .SetId(10)
                .SetName("Построенный меч")
                .SetDamage(30)
                .Build();

            Assert.AreEqual(10, weapon.Id);
            Assert.AreEqual("Построенный меч", weapon.Name);
            Assert.AreEqual(30, weapon.Damage);
            Assert.AreEqual(ItemType.Weapon, weapon.Type);
        }

        [TestMethod]
        public void Potion_Use_ChangesIsUsed_AndGetInfoText()
        {
            Potion potion = new Potion(1, "Зелье", 20);

            string infoBefore = potion.GetInfo();
            bool usedBefore = potion.IsUsed;

            potion.Use();

            string infoAfter = potion.GetInfo();
            bool usedAfter = potion.IsUsed;

            Assert.IsFalse(usedBefore);
            Assert.IsTrue(usedAfter);

            Assert.IsTrue(infoBefore.Contains("не использовано"));
            Assert.IsTrue(infoAfter.Contains("использовано"));
        }

        [TestMethod]
        public void QuestItem_GetInfo_ContainsDescription()
        {
            QuestItem questItem = new QuestItem(1, "Амулет", "Открывает портал");

            string info = questItem.GetInfo();

            Assert.IsTrue(info.Contains("Амулет"));
            Assert.IsTrue(info.Contains("Открывает портал"));
        }
    }
}
