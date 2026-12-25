using System;
using System.Collections.Generic;
using DungeonAdventure.Items;
using DungeonAdventure.Player;
using UnityEngine;

namespace DungeonAdventure.SaveSystem
{
    /// <summary>
    /// Lượt chơi hiện tại: hồ sơ nhân vật và những gì đã làm trong các màn.
    /// Là ScriptableObject để mọi Prefab tham chiếu được mà không cần Singleton.
    /// Dữ liệu chỉ sống khi đang chơi, không ghi ngược vào asset.
    /// </summary>
    [CreateAssetMenu(menuName = "Dungeon Adventure/Game Session", fileName = "GameSession")]
    public sealed class GameSession : ScriptableObject
    {
        [SerializeField] private PlayerConfig config;
        [SerializeField] private ItemDatabase itemDatabase;
        [Tooltip("Mặc sẵn từ đầu game. Bản lưu cũ còn trống ô nào thì cũng được bù món ở ô đó.")]
        [SerializeField] private EquipmentData[] startingEquipment = new EquipmentData[0];

        [Header("Rương Kiếm sắt có kèm Cung sắt")]
        [SerializeField] private EquipmentData ironSword;
        [SerializeField] private EquipmentData ironBow;

        [NonSerialized] private PlayerProfile profile;
        [NonSerialized] private string runId;
        [NonSerialized] private readonly HashSet<string> completedObjects = new HashSet<string>();

        public PlayerConfig Config => config;
        public PlayerProfile Profile => profile;
        public bool IsActive => profile != null;

        /// <summary>Mã lượt chơi: giữ nguyên khi chơi lại từ bản lưu, đổi mới khi bắt đầu lượt khác.</summary>
        public string RunId
        {
            get
            {
                if (string.IsNullOrEmpty(runId))
                {
                    runId = Guid.NewGuid().ToString("N");
                }

                return runId;
            }
        }

        /// <summary>Có file lưu hợp lệ hay không. SaveManager cập nhật.</summary>
        public bool HasSave { get; set; }

        public StatBlock Stats => ProgressionRules.CalculateStats(profile, config);

        public void StartNew()
        {
            completedObjects.Clear();
            runId = Guid.NewGuid().ToString("N");
            profile = new PlayerProfile();
            EquipStartingItems();
            StatBlock stats = Stats;
            profile.Health = stats.MaxHealth;
            profile.Mana = stats.MaxMana;
        }

        public void Clear()
        {
            profile = null;
            runId = null;
            completedObjects.Clear();
        }

        /// <summary>Đánh dấu quái đã hạ, rương đã mở, cửa đã mở.</summary>
        public void MarkCompleted(string objectId)
        {
            if (!string.IsNullOrEmpty(objectId))
            {
                completedObjects.Add(objectId);
            }
        }

        public bool IsCompleted(string objectId)
        {
            return !string.IsNullOrEmpty(objectId) && completedObjects.Contains(objectId);
        }

        public SaveData Capture()
        {
            var data = new SaveData
            {
                runId = RunId,
                scene = profile.SceneName,
                spawnPoint = profile.SpawnPointId,
                playTime = profile.PlayTime,
                level = profile.Level,
                experience = profile.Experience,
                health = profile.Health,
                mana = profile.Mana,
                gold = profile.Wallet.Gold,
                healthUpgrades = profile.HealthUpgrades,
                attackUpgrades = profile.AttackUpgrades,
                defenseUpgrades = profile.DefenseUpgrades,
                selectedWeapon = (int)profile.SelectedWeapon
            };

            foreach (InventorySystem.InventorySlot slot in profile.Inventory.Slots)
            {
                if (!slot.IsEmpty)
                {
                    data.inventory.Add(new SaveData.ItemEntry { id = slot.Item.Id, count = slot.Count });
                }
            }

            foreach (EquipmentData item in profile.Equipment.All)
            {
                data.equipment.Add(item.Id);
            }

            data.completedObjects.AddRange(completedObjects);
            return data;
        }

        public void Restore(SaveData data)
        {
            completedObjects.Clear();
            completedObjects.UnionWith(data.completedObjects);
            // Bản lưu cũ chưa có mã lượt chơi thì coi như một lượt mới.
            runId = string.IsNullOrEmpty(data.runId) ? Guid.NewGuid().ToString("N") : data.runId;

            profile = new PlayerProfile
            {
                SceneName = data.scene,
                SpawnPointId = data.spawnPoint,
                PlayTime = data.playTime
            };
            profile.RestoreProgress(data.level, data.experience, data.healthUpgrades, data.attackUpgrades, data.defenseUpgrades);
            profile.Wallet.Add(data.gold);

            foreach (SaveData.ItemEntry entry in data.inventory)
            {
                ItemData item = itemDatabase.Find(entry.id);
                if (item != null)
                {
                    profile.Inventory.TryAdd(item, entry.count);
                }
                else
                {
                    Debug.LogWarning($"Bỏ qua vật phẩm không còn tồn tại: {entry.id}");
                }
            }

            foreach (string id in data.equipment)
            {
                if (itemDatabase.Find(id) is EquipmentData equipment)
                {
                    profile.Equipment.Equip(equipment);
                }
            }

            EquipStartingItems();
            AddMissingIronBow();
            profile.SelectedWeapon = Enum.IsDefined(typeof(WeaponSlot), data.selectedWeapon)
                ? (WeaponSlot)data.selectedWeapon
                : WeaponSlot.Melee;

            StatBlock stats = Stats;
            profile.Health = Mathf.Clamp(data.health, 1, stats.MaxHealth);
            profile.Mana = Mathf.Clamp(data.mana, 0, stats.MaxMana);
        }

        /// <summary>Bảo đảm còn ít nhất một phần máu, để chơi lại từ bản lưu lúc gần chết không bị kẹt.</summary>
        public void EnsureMinimumHealth(float ratio)
        {
            profile.Health = Mathf.Max(profile.Health, Mathf.CeilToInt(Stats.MaxHealth * ratio));
        }

        /// <summary>Bản lưu mở rương Kiếm sắt từ khi rương chưa có Cung sắt thì không lấy lại được, nên bù ở đây.</summary>
        private void AddMissingIronBow()
        {
            if (!Owns(ironSword) || Owns(ironBow))
            {
                return;
            }

            EquipmentData previous = profile.Equipment.Equip(ironBow);
            if (previous != null)
            {
                profile.Inventory.TryAdd(previous);
            }
        }

        private bool Owns(EquipmentData item)
        {
            return profile.Equipment.Get(item.Slot) == item || profile.Inventory.CountOf(item) > 0;
        }

        private void EquipStartingItems()
        {
            foreach (EquipmentData item in startingEquipment)
            {
                if (profile.Equipment.Get(item.Slot) == null)
                {
                    profile.Equipment.Equip(item);
                }
            }
        }
    }
}
