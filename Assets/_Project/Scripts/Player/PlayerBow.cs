using System.Collections;
using System.Collections.Generic;
using DungeonAdventure.Combat;
using DungeonAdventure.Core;
using DungeonAdventure.Items;
using DungeonAdventure.SaveSystem;
using UnityEngine;

namespace DungeonAdventure.Player
{
    /// <summary>
    /// Bắn cung: giương cung, thả tên rồi hạ cung. PlayerCombat và PlayerSkill quyết định lúc nào được bắn.
    /// Không dùng hoạt ảnh Attack vì hoạt ảnh đó vẽ sẵn thanh kiếm; hình cung là một Sprite riêng.
    /// </summary>
    public sealed class PlayerBow : MonoBehaviour
    {
        private static readonly Vector2 ChestOffset = new Vector2(0f, 0.45f);
        private const float HoldDistance = 0.45f;
        private const float MuzzleDistance = 0.6f;
        private const float ArrowRadius = 0.1f;

        [SerializeField] private GameSession session;
        [SerializeField] private PlayerConfig config;
        [SerializeField] private PlayerStats stats;
        [SerializeField] private ProjectilePool arrowPool;
        [SerializeField] private SpriteRenderer bowRenderer;
        [Tooltip("Tường và quái: có gì chắn trước ngực thì tên xuất phát từ ngực.")]
        [SerializeField] private LayerMask blockingLayers;
        [SerializeField] private AudioClipEventChannel sfxRequested;
        [SerializeField] private AudioClip shootClip;

        /// <summary>Cung đang được giương trên tay.</summary>
        public bool IsDrawn => bowRenderer.enabled;

        private void OnDisable()
        {
            // Chết giữa lúc giương cung thì coroutine bị dừng, phải tự cất cung.
            if (bowRenderer != null)
            {
                bowRenderer.enabled = false;
            }
        }

        /// <param name="arrows">Số mũi tên bắn cùng lúc.</param>
        /// <param name="spread">Góc giữa hai mũi tên cạnh nhau, tính bằng độ.</param>
        /// <param name="multiplier">Hệ số sát thương so với một phát bắn thường.</param>
        public IEnumerator Shoot(Vector2 facing, int arrows = 1, float spread = 0f, float multiplier = 1f)
        {
            Draw(facing);
            yield return new WaitForSeconds(config.bowWindup);

            Release(facing, arrows, spread, multiplier);
            yield return new WaitForSeconds(config.bowRecovery);

            bowRenderer.enabled = false;
        }

        private void Draw(Vector2 facing)
        {
            EquipmentData equipped = session.Profile.Equipment.Get(EquipmentSlotType.Ranged);
            if (equipped != null)
            {
                bowRenderer.sprite = equipped.Icon;
            }

            Transform bow = bowRenderer.transform;
            bow.localPosition = ChestOffset + facing * HoldDistance;
            bow.localRotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(facing.y, facing.x) * Mathf.Rad2Deg);

            // Quay lưng về phía màn hình thì người che cung.
            bowRenderer.sortingOrder = facing.y > 0f ? -1 : 1;
            bowRenderer.enabled = true;
        }

        private void Release(Vector2 facing, int arrows, float spread, float multiplier)
        {
            Vector2 chest = (Vector2)transform.position + ChestOffset;
            Vector2 muzzle = chest + facing * MuzzleDistance;

            // Đứng sát tường thì tên sẽ hiện ra bên kia tường, quái áp sát thì tên hiện ra sau lưng nó.
            // Gặp cả hai trường hợp đều thả tên ngay trước ngực.
            if (Physics2D.CircleCast(chest, ArrowRadius, facing, MuzzleDistance, blockingLayers))
            {
                muzzle = chest;
            }

            int attack = Mathf.RoundToInt(stats.Current.BowAttack * multiplier);
            HashSet<IDamageable> hits = arrows > 1 ? new HashSet<IDamageable>() : null;
            for (int i = 0; i < arrows; i++)
            {
                float angle = (i - (arrows - 1) * 0.5f) * spread;
                Vector2 direction = Quaternion.Euler(0f, 0f, angle) * facing;
                arrowPool.Get(muzzle).Launch(direction, config.arrowSpeed, attack, hits);
            }

            sfxRequested.RaiseIfSet(shootClip);
        }
    }
}
