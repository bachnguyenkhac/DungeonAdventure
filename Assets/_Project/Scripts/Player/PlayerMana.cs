using DungeonAdventure.SaveSystem;
using UnityEngine;

namespace DungeonAdventure.Player
{
    /// <summary>Mana của nhân vật, tự hồi từ từ; giá trị nằm trong hồ sơ để giữ nguyên khi đổi màn.</summary>
    public sealed class PlayerMana : MonoBehaviour
    {
        [SerializeField] private GameSession session;
        [SerializeField] private PlayerConfig config;

        private readonly ManaRegeneration regeneration = new ManaRegeneration();

        public bool IsFull => session.Profile.Mana >= session.Stats.MaxMana;

        private void Update()
        {
            int points = regeneration.Tick(Time.deltaTime, config.manaPerSecond, IsFull);
            if (points > 0)
            {
                Restore(points);
            }
        }

        public bool TrySpend(int amount)
        {
            if (session.Profile.Mana < amount)
            {
                return false;
            }

            session.Profile.Mana -= amount;
            return true;
        }

        public void Restore(int amount)
        {
            session.Profile.Mana = Mathf.Min(session.Stats.MaxMana, session.Profile.Mana + amount);
        }
    }
}
