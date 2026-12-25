using DungeonAdventure.Items;
using UnityEditor;
using UnityEngine;

namespace DungeonAdventure.Tests
{
    /// <summary>Nạp dữ liệu thật của game để test luôn khớp với bản đang chơi.</summary>
    internal static class TestData
    {
        public const string Data = "Assets/_Project/ScriptableObjects/";

        public static T Load<T>(string path) where T : Object
        {
            return AssetDatabase.LoadAssetAtPath<T>(Data + path + ".asset");
        }

        public static ItemData Potion => Load<ItemData>("Items/HealthPotion");
        public static EquipmentData Sword => Load<EquipmentData>("Weapons/IronSword");
        public static EquipmentData Armor => Load<EquipmentData>("Items/LeatherArmor");
        public static EquipmentData Bow => Load<EquipmentData>("Weapons/WoodBow");
        public static EquipmentData IronBow => Load<EquipmentData>("Weapons/IronBow");
    }
}
