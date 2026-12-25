using UnityEngine;

namespace DungeonAdventure.Player
{
    /// <summary>Chỉ số gốc và mức tăng của nhân vật.</summary>
    [CreateAssetMenu(menuName = "Dungeon Adventure/Player Config", fileName = "PlayerConfig")]
    public sealed class PlayerConfig : ScriptableObject
    {
        [Header("Cấp 1")]
        [Min(1)] public int baseHealth = 100;
        [Min(0)] public int baseMana = 50;
        [Tooltip("Số mana tự hồi mỗi giây.")]
        [Min(0f)] public float manaPerSecond = 1f;
        [Min(1)] public int baseAttack = 12;
        [Min(0)] public int baseDefense = 2;
        [Min(0.1f)] public float moveSpeed = 4f;

        [Header("Mỗi cấp")]
        [Min(0)] public int healthPerLevel = 10;
        [Min(0)] public int attackPerLevel = 2;
        [Min(1)] public int maxLevel = 10;
        [Min(1)] public int experiencePerLevel = 50;

        [Header("Đánh thường")]
        [Min(0.05f)] public float attackCooldown = 0.45f;
        [Min(0f)] public float attackWindup = 0.08f;
        public Vector2 attackSize = new Vector2(1.5f, 1.3f);
        [Min(0f)] public float attackReach = 0.85f;
        [Min(0f)] public float attackKnockback = 5f;

        [Header("Bắn cung")]
        [Min(0.05f)] public float bowCooldown = 0.7f;
        [Tooltip("Thời gian giương cung trước khi tên rời dây.")]
        [Min(0f)] public float bowWindup = 0.15f;
        [Min(0f)] public float bowRecovery = 0.15f;
        [Min(1f)] public float arrowSpeed = 12f;

        [Header("Kỹ năng (dùng chung cho kiếm và cung)")]
        [Min(0)] public int skillManaCost = 15;
        [Min(0.1f)] public float skillCooldown = 4f;

        [Header("Chém xoáy (kiếm)")]
        [Min(0.1f)] public float skillMultiplier = 1.5f;
        [Min(0.1f)] public float skillRadius = 1.9f;

        [Header("Loạt tên (cung)")]
        [Min(1)] public int volleyArrows = 3;
        [Tooltip("Sát thương so với một phát bắn thường. Mỗi con quái chỉ trúng một lần trong một loạt.")]
        [Min(0.1f)] public float volleyMultiplier = 3f;
        [Tooltip("Góc giữa hai mũi tên cạnh nhau, tính bằng độ.")]
        [Min(0f)] public float volleySpread = 15f;

        [Header("Bàn thờ nâng cấp")]
        [Min(1)] public int upgradeBaseCost = 50;
        [Min(0)] public int upgradeHealth = 10;
        [Min(0)] public int upgradeAttack = 2;
        [Min(0)] public int upgradeDefense = 1;
    }
}
