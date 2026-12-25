using DungeonAdventure.Combat;
using DungeonAdventure.Player;
using NUnit.Framework;
using UnityEngine;

namespace DungeonAdventure.Tests
{
    public sealed class CombatTests
    {
        [TestCase(12, 2, 10)]
        [TestCase(5, 5, 1)]
        [TestCase(1, 100, 1)]
        public void Damage_IsAttackMinusDefense_AtLeastOne(int attack, int defense, int expected)
        {
            Assert.AreEqual(expected, DamageCalculator.Calculate(attack, defense));
        }

        [Test]
        public void Health_DiesOnce_AndIgnoresLaterHits()
        {
            var health = new GameObject("test").AddComponent<Health>();
            int deaths = 0;
            health.Died += () => deaths++;
            health.Initialize(20, 20, 0);

            Assert.IsTrue(health.TakeDamage(new DamageInfo(15, Vector2.zero)));
            Assert.IsTrue(health.TakeDamage(new DamageInfo(15, Vector2.zero)));
            Assert.IsFalse(health.TakeDamage(new DamageInfo(15, Vector2.zero)));
            health.Heal(10);

            Assert.AreEqual(0, health.Current);
            Assert.AreEqual(1, deaths);
            Object.DestroyImmediate(health.gameObject);
        }

        [Test]
        public void Health_HealStopsAtMax()
        {
            var health = new GameObject("test").AddComponent<Health>();
            health.Initialize(100, 90, 0);
            health.Heal(40);
            Assert.AreEqual(100, health.Current);
            Object.DestroyImmediate(health.gameObject);
        }

        [Test]
        public void Health_ShieldAbsorbsDamageBeforeHealth()
        {
            var health = new GameObject("test").AddComponent<Health>();
            health.Initialize(100, 100, 0, 30, 30);

            Assert.IsTrue(health.TakeDamage(new DamageInfo(12, Vector2.zero)));
            Assert.AreEqual(18, health.Shield);
            Assert.AreEqual(100, health.Current);

            Assert.IsTrue(health.TakeDamage(new DamageInfo(25, Vector2.zero)));
            Assert.AreEqual(0, health.Shield);
            Assert.AreEqual(93, health.Current);

            Assert.IsTrue(health.TakeDamage(new DamageInfo(10, Vector2.zero)));
            Assert.AreEqual(83, health.Current);
            Object.DestroyImmediate(health.gameObject);
        }

        [Test]
        public void Health_ConfigureWithShield_FillsNewShield()
        {
            var health = new GameObject("test").AddComponent<Health>();
            health.Initialize(100, 80, 2);
            Assert.AreEqual(0, health.ShieldMax);

            health.Configure(140, 6, 30);
            Assert.AreEqual(140, health.Max);
            Assert.AreEqual(120, health.Current);
            Assert.AreEqual(30, health.ShieldMax);
            Assert.AreEqual(30, health.Shield);
            Object.DestroyImmediate(health.gameObject);
        }

        [Test]
        public void MoveDirection_SnapsToEightDirectionsAtSameSpeed()
        {
            Assert.AreEqual(Vector2.zero, MoveDirection.Resolve(new Vector2(0.1f, 0.1f)));
            Assert.AreEqual(Vector2.right, MoveDirection.Resolve(new Vector2(0.9f, 0.3f)));
            Assert.AreEqual(Vector2.down, MoveDirection.Resolve(new Vector2(0f, -1f)));
            Assert.AreEqual(Vector2.left, MoveDirection.Resolve(new Vector2(-1f, 0f)));
            foreach (Vector2 corner in new[] { new Vector2(1f, 1f), new Vector2(-1f, 1f), new Vector2(-1f, -1f), new Vector2(1f, -1f) })
            {
                Vector2 direction = MoveDirection.Resolve(corner * 0.6f);
                Assert.AreEqual(1f, direction.magnitude, 0.001f);
                Assert.AreEqual(1f, Vector2.Dot(direction, corner.normalized), 0.001f);
            }
        }

        [Test]
        public void MoveDirection_FacesOnlyFourDirections()
        {
            Vector2 upRight = MoveDirection.Resolve(new Vector2(1f, 1f));
            Assert.AreEqual(Vector2.right, MoveDirection.Face(upRight, Vector2.right));
            Assert.AreEqual(Vector2.up, MoveDirection.Face(upRight, Vector2.up));
            Assert.AreEqual(Vector2.right, MoveDirection.Face(upRight, Vector2.left));
            Assert.AreEqual(Vector2.up, MoveDirection.Face(Vector2.up, Vector2.right));
            Assert.AreEqual(Vector2.left, MoveDirection.Face(Vector2.zero, Vector2.left));
        }

        [Test]
        public void ManaRegeneration_GivesWholePointsOverTime()
        {
            var regeneration = new ManaRegeneration();
            int total = 0;
            for (int frame = 0; frame < 605; frame++)
            {
                total += regeneration.Tick(1f / 60f, 1f, false);
            }

            Assert.AreEqual(10, total);

            // Đầy rồi thì không để dành phần lẻ cho lần sau.
            regeneration.Tick(0.9f, 1f, false);
            Assert.AreEqual(0, regeneration.Tick(5f, 1f, true));
            Assert.AreEqual(0, regeneration.Tick(0.5f, 1f, false));
        }
    }
}
