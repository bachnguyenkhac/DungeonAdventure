using System.Linq;
using DungeonAdventure.Combat;
using DungeonAdventure.Core;
using DungeonAdventure.Enemy;
using DungeonAdventure.Items;
using NUnit.Framework;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace DungeonAdventure.Tests
{
    /// <summary>Kiểm tra độ khó đã được dựng vào từng Scene, không chỉ nằm trong code của công cụ.</summary>
    public sealed class DungeonBalanceTests
    {
        private Scene scene;

        [TearDown]
        public void TearDown()
        {
            if (scene.IsValid())
            {
                EditorSceneManager.CloseScene(scene, true);
            }
        }

        [TestCase(SceneNames.Dungeon01, "IronSword", "IronBow")]
        [TestCase(SceneNames.Dungeon02, "LeatherArmor")]
        public void FirstChest_HoldsDesignedGear(string floor, params string[] expected)
        {
            Open(floor);
            Chest chest = All<Chest>().Single(item => item.GetComponent<PersistentId>().Value.StartsWith(floor + "/1_"));
            SerializedProperty contents = new SerializedObject(chest).FindProperty("contents");
            string[] names = Enumerable.Range(0, contents.arraySize)
                .Select(i => contents.GetArrayElementAtIndex(i).FindPropertyRelative("item").objectReferenceValue.name).ToArray();
            CollectionAssert.AreEqual(expected, names);
        }

        [TestCase(SceneNames.Dungeon01, 1f, 1f)]
        [TestCase(SceneNames.Dungeon02, 1.4f, 1.5f)]
        [TestCase(SceneNames.DungeonBoss, 1.7f, 2f)]
        public void Enemies_GetStrongerOnDeeperFloors(string floor, float health, float attack)
        {
            Open(floor);
            EnemyController[] enemies = All<EnemyController>();
            Assert.IsNotEmpty(enemies);
            foreach (EnemyController enemy in enemies)
            {
                bool isBoss = enemy.GetComponent<BossController>() != null;
                Assert.AreEqual(isBoss ? 1f : health, enemy.HealthMultiplier, enemy.name);
                Assert.AreEqual(isBoss ? 1f : attack, enemy.AttackMultiplier, enemy.name);
            }
        }

        /// <summary>Bản lưu nhớ quái đã hạ và rương đã mở theo mã, nên mã phải có đủ và không trùng.</summary>
        [TestCase(SceneNames.Dungeon01)]
        [TestCase(SceneNames.Dungeon02)]
        [TestCase(SceneNames.DungeonBoss)]
        public void SavedObjects_HaveUniqueIds(string floor)
        {
            Open(floor);
            string[] ids = All<PersistentId>().Select(item => item.Value).ToArray();
            CollectionAssert.AllItemsAreUnique(ids);
            Assert.IsTrue(ids.All(id => id.StartsWith(floor + "/")), "Có vật thể thiếu mã.");
        }

        // Người chơi cấp 3 ở Tầng 2: tấn công 16 + 12 của Kiếm sắt, phòng thủ 3 + 2 của Giáp da.
        [TestCase("Goblin", 2, 7)]
        [TestCase("Skeleton", 3, 10)]
        [TestCase("Mage", 2, 13)]
        public void FloorTwoFights_MatchDesign(string enemy, int hitsToKill, int damageTaken)
        {
            EnemyData data = TestData.Load<EnemyData>("Enemies/" + enemy);
            var strength = new EnemyStrength(data, 1.4f, 1.5f);
            int perHit = DamageCalculator.Calculate(28, data.defense);
            Assert.AreEqual(hitsToKill, Mathf.CeilToInt((float)strength.Health / perHit));
            Assert.AreEqual(damageTaken, DamageCalculator.Calculate(strength.Attack, 5));
        }

        private void Open(string name)
        {
            scene = EditorSceneManager.OpenScene($"Assets/_Project/Scenes/{name}.unity", OpenSceneMode.Additive);
        }

        private T[] All<T>() where T : Component
        {
            return scene.GetRootGameObjects().SelectMany(root => root.GetComponentsInChildren<T>(true)).ToArray();
        }
    }
}
