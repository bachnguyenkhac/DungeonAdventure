using DungeonAdventure.Combat;
using DungeonAdventure.Core;
using DungeonAdventure.Enemy;
using DungeonAdventure.Items;
using DungeonAdventure.Player;
using DungeonAdventure.SaveSystem;
using DungeonAdventure.Scoring;
using UnityEditor;
using UnityEngine.InputSystem;

namespace DungeonAdventure.EditorTools
{
    /// <summary>Tạo dữ liệu cấu hình: vật phẩm, quái, nhân vật, lượt chơi và các bể đối tượng.</summary>
    internal static class DataBuilder
    {
        public static ItemData HealthPotion => ProjectAssets.Asset<ConsumableData>(ProjectAssets.Data + "Items/HealthPotion.asset");
        public static ItemData ManaPotion => ProjectAssets.Asset<ConsumableData>(ProjectAssets.Data + "Items/ManaPotion.asset");
        public static ItemData Key => ProjectAssets.Asset<ItemData>(ProjectAssets.Data + "Items/Key.asset");
        public static ItemData IronSword => ProjectAssets.Asset<EquipmentData>(ProjectAssets.Data + "Weapons/IronSword.asset");
        public static ItemData WoodBow => ProjectAssets.Asset<EquipmentData>(ProjectAssets.Data + "Weapons/WoodBow.asset");
        public static ItemData IronBow => ProjectAssets.Asset<EquipmentData>(ProjectAssets.Data + "Weapons/IronBow.asset");
        public static ItemData LeatherArmor => ProjectAssets.Asset<EquipmentData>(ProjectAssets.Data + "Items/LeatherArmor.asset");
        public static ItemData VitalityRing => ProjectAssets.Asset<EquipmentData>(ProjectAssets.Data + "Items/VitalityRing.asset");
        public static PlayerConfig Config => ProjectAssets.Asset<PlayerConfig>(ProjectAssets.Data + "Player/PlayerConfig.asset");
        public static GameSession Session => ProjectAssets.Asset<GameSession>(ProjectAssets.Data + "Player/GameSession.asset");
        public static LeaderboardService Leaderboard => ProjectAssets.Asset<LeaderboardService>(ProjectAssets.Data + "Player/Leaderboard.asset");
        public static InputReader Input => ProjectAssets.Asset<InputReader>(ProjectAssets.Data + "Player/InputReader.asset");
        public static TransformAnchor PlayerAnchor => ProjectAssets.Asset<TransformAnchor>(ProjectAssets.Data + "Player/PlayerAnchor.asset");
        public static GameSettings Settings => ProjectAssets.Asset<GameSettings>(ProjectAssets.Data + "Player/GameSettings.asset");

        public static EffectPool Effect(string name) => ProjectAssets.Asset<EffectPool>($"{ProjectAssets.Data}Pools/{name}Effect.asset");
        public static ProjectilePool Projectile(string name) => ProjectAssets.Asset<ProjectilePool>($"{ProjectAssets.Data}Pools/{name}.asset");
        public static DamagePopupPool Popups => ProjectAssets.Asset<DamagePopupPool>(ProjectAssets.Data + "Pools/DamagePopup.asset");
        public static EnemyData Enemy(string name) => ProjectAssets.Asset<EnemyData>($"{ProjectAssets.Data}Enemies/{name}.asset");

        public static void BuildAll()
        {
            Item(HealthPotion, "health_potion", "Thuốc hồi máu", "Hồi 40 máu.", "HealthPotion", ItemType.Consumable, 9, "healthRestored", 40);
            Item(ManaPotion, "mana_potion", "Thuốc hồi mana", "Hồi 25 mana.", "ManaPotion", ItemType.Consumable, 9, "manaRestored", 25);
            Item(Key, "key", "Chìa khóa", "Mở một cánh cửa khóa rồi biến mất.", "Key", ItemType.Key, 9);
            Item(IronSword, "iron_sword", "Kiếm sắt", "+12 tấn công.", "IronSword", ItemType.Equipment, 1,
                "slot", EquipmentSlotType.Weapon, "attackBonus", 12);
            Item(WoodBow, "wood_bow", "Cung gỗ", "+6 tấn công khi bắn. Đánh từ xa.", "WoodBow", ItemType.Equipment, 1,
                "slot", EquipmentSlotType.Ranged, "attackBonus", 6);
            // Giữ mã cũ "steel_bow" để bản lưu trước khi đổi tên vẫn đọc được.
            Item(IronBow, "steel_bow", "Cung sắt", "+12 tấn công khi bắn. Đánh từ xa.", "IronBow", ItemType.Equipment, 1,
                "slot", EquipmentSlotType.Ranged, "attackBonus", 12);
            Item(LeatherArmor, "leather_armor", "Giáp da", "+2 phòng thủ, +40 máu tối đa, +30 máu ảo.", "LeatherArmor", ItemType.Equipment, 1,
                "slot", EquipmentSlotType.Armor, "defenseBonus", 2, "maxHealthBonus", 40, "shieldBonus", 30);
            Item(VitalityRing, "vitality_ring", "Nhẫn sinh lực", "+20 máu tối đa.", "VitalityRing", ItemType.Equipment, 1,
                "slot", EquipmentSlotType.Accessory, "maxHealthBonus", 20);

            var database = ProjectAssets.Asset<ItemDatabase>(ProjectAssets.Data + "Items/ItemDatabase.asset");
            Inspector.Set(database, "items", new[] { HealthPotion, ManaPotion, Key, IronSword, WoodBow, IronBow, LeatherArmor, VitalityRing });
            Inspector.Set(Session, "config", Config, "itemDatabase", database, "startingEquipment", new[] { WoodBow },
                "ironSword", IronSword, "ironBow", IronBow);
            EditorUtility.SetDirty(Config);
            Inspector.Set(Input, "actions", ProjectAssets.Load<InputActionAsset>(ProjectAssets.Root + "Settings/DungeonInputActions.inputactions"));

            EnemyStats("Slime", "Slime", 30, 6, 0, 1.5f, 4f, 0.8f, 1.4f, 0.35f, 0f, 10, 5, HealthPotion, 0.05f);
            EnemyStats("Goblin", "Goblin", 35, 8, 0, 3.5f, 6f, 0.9f, 1.1f, 0.3f, 2.4f, 15, 12, HealthPotion, 0.08f);
            EnemyStats("Skeleton", "Skeleton", 50, 10, 2, 2.2f, 5f, 1f, 1.3f, 0.4f, 0f, 20, 10, HealthPotion, 0.1f);
            EnemyStats("Mage", "Mage", 40, 12, 0, 2f, 7f, 5f, 2f, 0.5f, 3.5f, 25, 15, ManaPotion, 0.2f);
            EnemyStats("Boss", "Chúa Ngục", 900, 30, 4, 2.5f, 12f, 1.6f, 1.1f, 0.5f, 0f, 200, 100, null, 0f);
            Inspector.Set(Enemy("Boss"), "immuneToStagger", true, "attackRecovery", 0.55f, "patrolRadius", 1.5f);
        }

        private static void Item(ItemData item, string id, string title, string description, string icon, ItemType type,
            int stack, params object[] extra)
        {
            Inspector.Set(item, "id", id, "displayName", title, "description", description,
                "icon", ProjectAssets.Sprite("UI/Icon_" + icon), "type", type, "maxStack", stack);
            Inspector.Set(item, extra);
        }

        private static void EnemyStats(string asset, string title, int health, int attack, int defense, float speed,
            float detection, float range, float cooldown, float windup, float retreat, int experience, int gold,
            ItemData drop, float chance)
        {
            EnemyData data = Enemy(asset);
            Inspector.Set(data, "displayName", title, "health", health, "attack", attack, "defense", defense,
                "moveSpeed", speed, "detectionRange", detection, "attackRange", range, "attackCooldown", cooldown,
                "attackWindup", windup, "retreatDistance", retreat, "experience", experience, "gold", gold);
            Inspector.Set(data, "drops", drop == null ? new object[0] : new object[] { new object[] { "item", drop, "chance", chance } });
        }
    }
}
