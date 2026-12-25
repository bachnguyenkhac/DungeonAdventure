using DungeonAdventure.InventorySystem;
using DungeonAdventure.Items;
using DungeonAdventure.Player;
using NUnit.Framework;

namespace DungeonAdventure.Tests
{
    public sealed class ProgressionTests
    {
        private static PlayerConfig Config => TestData.Load<PlayerConfig>("Player/PlayerConfig");

        [Test]
        public void ClearingEverythingBeforeBoss_ReachesLevelFive()
        {
            var profile = new PlayerProfile();
            profile.AddExperience(530, Config);
            Assert.AreEqual(5, profile.Level);
            Assert.AreEqual(30, profile.Experience);
        }

        [Test]
        public void StatsAtLevelFive_WithGear_MatchDesign()
        {
            var profile = new PlayerProfile();
            profile.AddExperience(530, Config);
            profile.Equipment.Equip(TestData.Sword);
            profile.Equipment.Equip(TestData.Armor);

            StatBlock stats = ProgressionRules.CalculateStats(profile, Config);
            Assert.AreEqual(180, stats.MaxHealth, "Áo giáp da cộng thêm 40 máu tối đa.");
            Assert.AreEqual(32, stats.Attack, "Kiếm sắt cộng 12 tấn công.");
            Assert.AreEqual(6, stats.Defense, "Giáp da cộng 2 phòng thủ.");
            Assert.AreEqual(30, stats.MaxShield, "Giáp da tạo 30 máu ảo.");
        }

        [Test]
        public void EquipFromInventory_SwapsOldItemBackIntoBag()
        {
            var profile = new PlayerProfile();
            Assert.IsFalse(profile.EquipFromInventory(TestData.Sword), "Không có trong túi thì không mặc được.");

            Assert.IsTrue(profile.Inventory.TryAdd(TestData.Sword));
            Assert.IsTrue(profile.EquipFromInventory(TestData.Sword));
            Assert.AreSame(TestData.Sword, profile.Equipment.Get(EquipmentSlotType.Weapon));
            Assert.AreEqual(0, profile.Inventory.CountOf(TestData.Sword));

            Assert.IsTrue(profile.Inventory.TryAdd(TestData.Sword));
            Assert.IsTrue(profile.EquipFromInventory(TestData.Sword));
            Assert.AreEqual(1, profile.Inventory.CountOf(TestData.Sword), "Món cũ ở cùng ô phải được cất lại vào túi.");
        }

        [Test]
        public void Level_StopsAtMaximum()
        {
            var profile = new PlayerProfile();
            profile.AddExperience(1000000, Config);
            Assert.AreEqual(Config.maxLevel, profile.Level);
        }

        [Test]
        public void Upgrade_CostsMoreEachTime_AndNeedsGold()
        {
            var profile = new PlayerProfile();
            profile.Wallet.Add(120);
            Assert.IsTrue(profile.TryBuyUpgrade(UpgradeType.Attack, Config));
            Assert.AreEqual(70, profile.Wallet.Gold);
            Assert.IsFalse(profile.TryBuyUpgrade(UpgradeType.Attack, Config));
            Assert.AreEqual(1, profile.AttackUpgrades);
        }

        [Test]
        public void Inventory_StacksAndRejectsWhenFull()
        {
            var inventory = new Inventory(2);
            Assert.IsTrue(inventory.TryAdd(TestData.Potion, 9));
            Assert.IsTrue(inventory.TryAdd(TestData.Potion, 8));
            Assert.IsFalse(inventory.TryAdd(TestData.Potion, 2), "Không được thêm một phần.");
            Assert.AreEqual(17, inventory.CountOf(TestData.Potion));
            Assert.IsFalse(inventory.TryRemove(TestData.Potion, 18));
            Assert.IsTrue(inventory.TryRemove(TestData.Potion, 17));
            Assert.IsTrue(inventory.Slots[0].IsEmpty);
        }

        [Test]
        public void Equip_ReturnsPreviousItem()
        {
            var slots = new EquipmentSlots();
            Assert.IsNull(slots.Equip(TestData.Sword));
            Assert.AreSame(TestData.Sword, slots.Equip(TestData.Sword));
        }

        [Test]
        public void BowAndSword_DoNotBoostEachOther()
        {
            var profile = new PlayerProfile();
            profile.Equipment.Equip(TestData.Bow);
            StatBlock start = ProgressionRules.CalculateStats(profile, Config);
            Assert.AreEqual(12, start.Attack);
            Assert.AreEqual(18, start.BowAttack);

            profile.Equipment.Equip(TestData.Sword);
            StatBlock armed = ProgressionRules.CalculateStats(profile, Config);
            Assert.AreEqual(24, armed.Attack);
            Assert.AreEqual(18, armed.BowAttack);
        }

        [Test]
        public void IronBow_HitsAsHardAsSword_ButShootsSlower()
        {
            var profile = new PlayerProfile();
            profile.Equipment.Equip(TestData.Sword);
            profile.Equipment.Equip(TestData.IronBow);
            StatBlock stats = ProgressionRules.CalculateStats(profile, Config);
            Assert.AreEqual(stats.Attack, stats.BowAttack);
            float ratio = Config.attackCooldown / Config.bowCooldown * stats.BowAttack / stats.Attack;
            Assert.That(ratio, Is.InRange(0.6f, 0.7f), "Cung an toàn hơn nên phải yếu hơn kiếm.");
        }

        [Test]
        public void IronBow_ReplacesWoodBow_AndKeepsItInBag()
        {
            var profile = new PlayerProfile();
            profile.Equipment.Equip(TestData.Bow);
            Assert.IsTrue(profile.Inventory.TryAdd(TestData.IronBow));
            Assert.IsTrue(profile.EquipFromInventory(TestData.IronBow));
            Assert.AreSame(TestData.IronBow, profile.Equipment.Get(EquipmentSlotType.Ranged));
            Assert.AreEqual(1, profile.Inventory.CountOf(TestData.Bow));
            Assert.AreNotSame(TestData.Bow.Icon, TestData.IronBow.Icon, "Hai cây cung phải khác hình.");
        }

        [Test]
        public void SelectingWeapon_NotifiesOnlyWhenChanged()
        {
            var profile = new PlayerProfile();
            int changes = 0;
            profile.Changed += () => changes++;
            Assert.AreEqual(WeaponSlot.Melee, profile.SelectedWeapon);
            profile.SelectedWeapon = WeaponSlot.Bow;
            profile.SelectedWeapon = WeaponSlot.Bow;
            Assert.AreEqual(1, changes);
        }
    }
}
