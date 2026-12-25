using System;
using System.Collections.Generic;
using UnityEngine;
using Random = UnityEngine.Random;

namespace DungeonAdventure.Enemy
{
    /// <summary>
    /// Chọn chỗ đá rơi: một viên ngay chỗ người chơi, các viên còn lại đặt chéo xung quanh.
    /// Bốn đường thẳng lên, xuống, trái, phải luôn để trống để đi thẳng hướng nào cũng né được.
    /// </summary>
    public static class RockfallPattern
    {
        /// <summary>Bán kính vùng đá rơi, tính bằng ô.</summary>
        public const float Radius = 1f;

        private const float Near = 1.9f;
        private const float Far = 3.6f;

        // Bốn viên gần xếp trước; viên nào vướng tường thì lấy chỗ xa hơn thay vào.
        private static readonly Vector2[] Offsets =
        {
            new Vector2(Near, Near), new Vector2(-Near, -Near), new Vector2(-Near, Near), new Vector2(Near, -Near),
            new Vector2(Far, Near), new Vector2(-Far, -Near), new Vector2(-Far, Near), new Vector2(Far, -Near),
            new Vector2(Near, Far), new Vector2(-Near, -Far), new Vector2(-Near, Far), new Vector2(Near, -Far)
        };

        public static void Choose(Vector2 target, int count, Func<Vector2, bool> isFree, float jitter, List<Vector2> result)
        {
            result.Clear();
            result.Add(target);
            foreach (Vector2 offset in Offsets)
            {
                if (result.Count >= count)
                {
                    return;
                }

                Vector2 point = target + offset + new Vector2(Random.Range(-jitter, jitter), Random.Range(-jitter, jitter));
                if (isFree(point))
                {
                    result.Add(point);
                }
            }
        }
    }
}
