using System;
using LionRockLegends.Core;
using UnityEngine;

namespace LionRockLegends.Gameplay
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class Enemy : MonoBehaviour
    {
        // Distance thresholds converted from Godot pixels (PPU = 100).
        private const float PixelsPerUnit = 100f;
        private const float StopDistance = 24f / PixelsPerUnit;    // 0.24 world units
        private const float AttackDistance = 32f / PixelsPerUnit;  // 0.32 world units

        [SerializeField] private int maxHp = 40;
        [SerializeField] private float speed = 90f / PixelsPerUnit; // 0.90 world units/s
        [SerializeField] private int damageToPlayer = 8;
        [SerializeField] private float attackInterval = 1.0f;

        private int _hp;
        private float _attackTimer;
        private Rigidbody2D _rb;
        private Transform _player;

        public event Action<Enemy> Defeated;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _rb.bodyType = RigidbodyType2D.Dynamic;
            _rb.gravityScale = 0f;
            _rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            _hp = maxHp;
            gameObject.tag = "Enemy";
        }

        private void Start()
        {
            GameObject playerObj = GameObject.FindWithTag("Player");
            if (playerObj != null)
            {
                _player = playerObj.transform;
            }
        }

        private void FixedUpdate()
        {
            if (_player == null)
            {
                _rb.linearVelocity = Vector2.zero;
                return;
            }

            Vector2 toPlayer = _player.position - transform.position;
            float distance = toPlayer.magnitude;

            if (distance > StopDistance)
            {
                _rb.linearVelocity = toPlayer.normalized * speed;
            }
            else
            {
                _rb.linearVelocity = Vector2.zero;
            }

            _attackTimer = Mathf.Max(_attackTimer - Time.fixedDeltaTime, 0f);
            if (distance <= AttackDistance && _attackTimer <= 0f)
            {
                if (GameState.Instance != null)
                {
                    GameState.Instance.Damage(damageToPlayer);
                }

                _attackTimer = attackInterval;
            }
        }

        public void TakeHit(int amount)
        {
            if (amount <= 0)
            {
                return;
            }

            _hp -= amount;
            if (_hp <= 0)
            {
                Defeated?.Invoke(this);
                Destroy(gameObject);
            }
        }
    }
}
