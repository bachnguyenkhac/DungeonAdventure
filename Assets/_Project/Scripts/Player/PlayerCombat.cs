using System.Collections;
using DungeonAdventure.Combat;
using DungeonAdventure.Core;
using DungeonAdventure.Items;
using DungeonAdventure.SaveSystem;
using UnityEngine;
using UnityEngine.EventSystems;

namespace DungeonAdventure.Player
{
    /// <summary>Đánh thường bằng vũ khí đang chọn: chém vùng trước mặt hoặc bắn cung theo hướng nhìn.</summary>
    public sealed class PlayerCombat : MonoBehaviour
    {
        private static readonly Vector2 ChestOffset = new Vector2(0f, 0.45f);
        private const float SwingDuration = 0.3f;

        [SerializeField] private GameSession session;
        [SerializeField] private InputReader input;
        [SerializeField] private PlayerConfig config;
        [SerializeField] private PlayerMovement movement;
        [SerializeField] private PlayerAnimator playerAnimator;
        [SerializeField] private PlayerStats stats;
        [SerializeField] private MeleeHitbox hitbox;
        [SerializeField] private PlayerBow bow;
        [SerializeField] private EffectPool slashEffect;
        [Tooltip("Vệt chém của kiếm gỗ, dùng khi chưa có thanh kiếm nào.")]
        [SerializeField] private EffectPool woodSlashEffect;
        [SerializeField] private AudioClipEventChannel sfxRequested;
        [SerializeField] private AudioClip swingClip;

        private float readyAt;
        private bool attackQueued;
        private bool queuedFromPointer;

        /// <summary>Đang trong động tác đánh hoặc kỹ năng.</summary>
        public bool IsBusy { get; set; }

        private void OnEnable()
        {
            input.AttackPressed += QueueAttack;
            input.MeleeSelected += SelectMelee;
            input.BowSelected += SelectBow;
        }

        private void OnDisable()
        {
            input.AttackPressed -= QueueAttack;
            input.MeleeSelected -= SelectMelee;
            input.BowSelected -= SelectBow;
            attackQueued = false;
        }

        private void SelectMelee() => session.Profile.SelectedWeapon = WeaponSlot.Melee;

        private void SelectBow() => session.Profile.SelectedWeapon = WeaponSlot.Bow;

        private void QueueAttack()
        {
            attackQueued = true;
            queuedFromPointer = input.LastAttackFromPointer;
        }

        private void Update()
        {
            if (!attackQueued)
            {
                return;
            }

            attackQueued = false;

            // Bấm chuột lên nút giao diện thì không tính là tấn công.
            bool clickedUi = queuedFromPointer && EventSystem.current != null && EventSystem.current.IsPointerOverGameObject();
            if (!clickedUi && !IsBusy && Time.time >= readyAt)
            {
                // Chốt vũ khí ngay lúc ra đòn. Hồi chiêu dùng chung nên đổi vũ khí liên tục không đánh nhanh hơn.
                bool shoots = session.Profile.SelectedWeapon == WeaponSlot.Bow;
                readyAt = Time.time + (shoots ? config.bowCooldown : config.attackCooldown);
                StartCoroutine(shoots ? ShootRoutine() : SwingRoutine());
            }
        }

        private IEnumerator ShootRoutine()
        {
            IsBusy = true;
            movement.CanMove = false;
            yield return bow.Shoot(movement.Facing);
            movement.CanMove = true;
            IsBusy = false;
        }

        private IEnumerator SwingRoutine()
        {
            IsBusy = true;
            movement.CanMove = false;
            Vector2 facing = movement.Facing;
            playerAnimator.PlayAttack(SwingDuration);
            sfxRequested.RaiseIfSet(swingClip);

            yield return new WaitForSeconds(config.attackWindup);

            Vector2 chest = (Vector2)transform.position + ChestOffset;
            Vector2 center = chest + facing * config.attackReach;
            Vector2 size = facing.x != 0f ? new Vector2(config.attackSize.y, config.attackSize.x) : config.attackSize;

            bool hasSword = session.Profile.Equipment.Get(EquipmentSlotType.Weapon) != null;
            OneShotEffect slash = (hasSword ? slashEffect : woodSlashEffect).Get(chest + facing * 0.6f);
            slash.transform.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(facing.y, facing.x) * Mathf.Rad2Deg);
            hitbox.StrikeBox(center, size, new DamageInfo(stats.Current.Attack, chest, config.attackKnockback));

            yield return new WaitForSeconds(SwingDuration - config.attackWindup);
            movement.CanMove = true;
            IsBusy = false;
        }
    }
}
