using UnityEngine;

namespace DungeonAdventure.Player
{
    /// <summary>Đổi hướng nhập bất kỳ thành hướng đi (8 hướng) và hướng nhìn (4 hướng, vì hình nhân vật chỉ vẽ 4 hướng).</summary>
    public static class MoveDirection
    {
        private const float DeadZone = 0.25f;
        private const float Diagonal = 0.70710678f;

        /// <summary>Hướng đi gần nhất trong 8 hướng, luôn dài 1 nên đi chéo không nhanh hơn đi thẳng.</summary>
        /// <param name="raw">Hướng thô từ bàn phím hoặc joystick.</param>
        public static Vector2 Resolve(Vector2 raw)
        {
            if (raw.magnitude < DeadZone)
            {
                return Vector2.zero;
            }

            int step = Mathf.RoundToInt(Mathf.Atan2(raw.y, raw.x) * Mathf.Rad2Deg / 45f);
            float angle = step * 45f * Mathf.Deg2Rad;
            var direction = new Vector2(Mathf.Round(Mathf.Cos(angle)), Mathf.Round(Mathf.Sin(angle)));
            return direction.x != 0f && direction.y != 0f ? direction * Diagonal : direction;
        }

        /// <summary>Đi chéo thì giữ hướng đang nhìn nếu vẫn hợp với hướng đi, để nhân vật không quay mặt qua lại.</summary>
        public static Vector2 Face(Vector2 direction, Vector2 facing)
        {
            if (direction == Vector2.zero || Vector2.Dot(direction, facing) > 0.1f)
            {
                return facing;
            }

            return direction.x != 0f ? new Vector2(Mathf.Sign(direction.x), 0f) : new Vector2(0f, Mathf.Sign(direction.y));
        }
    }
}
