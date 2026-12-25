using System.Collections;
using DungeonAdventure.Combat;
using DungeonAdventure.Core;
using DungeonAdventure.SaveSystem;
using UnityEngine;

namespace DungeonAdventure.Player
{
    /// <summary>Kỹ năng theo vũ khí đang chọn: kiếm chém xoáy quanh mình, cung bắn một loạt tên xòe ra. Dùng chung mana và hồi chiêu.</summary>
    public sealed class PlayerSkill : MonoBehaviour
    {
        private const float CastDuration = 0.35f;

        [SerializeField] private GameSession session;
        [SerializeField] private InputReader input;
        [SerializeField] private PlayerConfig config;
        [SerializeField] private PlayerCombat combat;
        [SerializeField] private PlayerMovement movement;
        [SerializeField] private PlayerBow bow;
        [SerializeField] private PlayerMana mana;
        [SerializeField] private PlayerStats stats;
        [SerializeField] private PlayerAnimator playerAnimator;
        [SerializeField] private MeleeHitbox hitbox;
        [SerializeField] private EffectPool spinEffect;
        [SerializeField] private AudioClipEventChannel sfxRequested;
        [SerializeField] private AudioClip spinClip;
        [SerializeField] private AudioClip denyClip;
        [SerializeField] private FloatEventChannel skillUsed;
        [SerializeField] private StringEventChannel toastRequested;

        private float readyAt;

        private void OnEnable()
        {
            input.SkillPressed += TryCast;
        }

        private void OnDisable()
        {
            input.SkillPressed -= TryCast;
        }

        private void TryCast()
        {
            if (combat.IsBusy || Time.time < readyAt)
            {
                return;
            }

            if (!mana.TrySpend(config.skillManaCost))
            {
                toastRequested.Raise("Không đủ mana");
                sfxRequested.RaiseIfSet(denyClip);
                return;
            }

            readyAt = Time.time + config.skillCooldown;
            skillUsed.Raise(config.skillCooldown);
            StartCoroutine(session.Profile.SelectedWeapon == WeaponSlot.Bow ? VolleyRoutine() : SpinRoutine());
        }

        private IEnumerator VolleyRoutine()
        {
            combat.IsBusy = true;
            movement.CanMove = false;
            yield return bow.Shoot(movement.Facing, config.volleyArrows, config.volleySpread, config.volleyMultiplier);
            movement.CanMove = true;
            combat.IsBusy = false;
        }

        private IEnumerator SpinRoutine()
        {
            combat.IsBusy = true;
            playerAnimator.PlayAttack(CastDuration);
            sfxRequested.RaiseIfSet(spinClip);

            Vector2 center = (Vector2)transform.position + Vector2.up * 0.4f;
            spinEffect.Get(center);
            int attack = Mathf.RoundToInt(stats.Current.Attack * config.skillMultiplier);
            hitbox.StrikeCircle(center, config.skillRadius, new DamageInfo(attack, center, config.attackKnockback * 1.4f));

            yield return new WaitForSeconds(CastDuration);
            combat.IsBusy = false;
        }
    }
}
