using DungeonAdventure.Player;
using DungeonAdventure.SaveSystem;
using UnityEngine;
using UnityEngine.UI;

namespace DungeonAdventure.UI
{
    /// <summary>Vẽ kỹ năng của vũ khí đang chọn, dùng cho ô Q trên HUD và nút kỹ năng cảm ứng.</summary>
    [RequireComponent(typeof(Image))]
    public sealed class SkillIcon : MonoBehaviour
    {
        [SerializeField] private GameSession session;
        [SerializeField] private Sprite swordSkill;
        [SerializeField] private Sprite bowSkill;

        private Image image;
        private PlayerProfile profile;

        private void Awake()
        {
            image = GetComponent<Image>();
        }

        private void OnEnable()
        {
            profile = session.Profile;
            profile.Changed += Redraw;
            Redraw();
        }

        private void OnDisable()
        {
            profile.Changed -= Redraw;
        }

        private void Redraw()
        {
            image.sprite = profile.SelectedWeapon == WeaponSlot.Bow ? bowSkill : swordSkill;
        }
    }
}
