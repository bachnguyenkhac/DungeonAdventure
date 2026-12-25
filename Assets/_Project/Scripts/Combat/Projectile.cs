using System.Collections.Generic;
using UnityEngine;

namespace DungeonAdventure.Combat
{
    /// <summary>Đạn bay thẳng, dừng khi trúng mục tiêu, trúng tường hoặc hết thời gian.</summary>
    [RequireComponent(typeof(Rigidbody2D))]
    public sealed class Projectile : MonoBehaviour
    {
        [SerializeField] private ProjectilePool pool;
        [SerializeField] private EffectPool impactEffect;
        [SerializeField] private LayerMask targetLayers;
        [SerializeField] private LayerMask obstacleLayers;
        [SerializeField, Min(0.1f)] private float lifetime = 4f;

        private Rigidbody2D body;
        private int attack;
        private float expiresAt;
        private HashSet<IDamageable> volleyHits;

        private void Awake()
        {
            body = GetComponent<Rigidbody2D>();
        }

        /// <param name="hits">Danh sách chung của các mũi tên trong một loạt: con nào đã trúng thì mũi sau bay xuyên qua, không trúng thêm.</param>
        public void Launch(Vector2 direction, float speed, int attackPower, HashSet<IDamageable> hits = null)
        {
            volleyHits = hits;
            attack = attackPower;
            expiresAt = Time.time + lifetime;
            float angle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
            transform.rotation = Quaternion.Euler(0f, 0f, angle);
            body.position = transform.position;
            body.linearVelocity = direction.normalized * speed;
        }

        private void Update()
        {
            if (Time.time >= expiresAt)
            {
                pool.Release(this);
            }
        }

        private void OnTriggerEnter2D(Collider2D other)
        {
            int layerBit = 1 << other.gameObject.layer;
            bool hitTarget = (targetLayers.value & layerBit) != 0 && !other.isTrigger;
            bool hitObstacle = (obstacleLayers.value & layerBit) != 0 && !other.isTrigger;
            if (!hitTarget && !hitObstacle)
            {
                return;
            }

            if (hitTarget)
            {
                var damageable = other.GetComponentInParent<IDamageable>();
                if (damageable != null && volleyHits != null && !volleyHits.Add(damageable))
                {
                    return;
                }

                damageable?.TakeDamage(new DamageInfo(attack, body.position - body.linearVelocity.normalized, 3f));
            }

            if (impactEffect != null)
            {
                impactEffect.Get(transform.position);
            }

            pool.Release(this);
        }
    }
}
