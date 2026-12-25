namespace DungeonAdventure.Player
{
    /// <summary>Cộng dồn thời gian thành từng điểm mana nguyên. Là lớp C# thuần để kiểm thử được.</summary>
    public sealed class ManaRegeneration
    {
        private float progress;

        /// <returns>Số điểm mana được hồi trong khoảng thời gian này.</returns>
        public int Tick(float seconds, float perSecond, bool isFull)
        {
            if (isFull)
            {
                progress = 0f;
                return 0;
            }

            progress += seconds * perSecond;
            int points = (int)progress;
            progress -= points;
            return points;
        }
    }
}
