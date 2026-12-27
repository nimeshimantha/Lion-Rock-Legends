using UnityEngine;

namespace LionRockLegends.Gameplay
{
    [RequireComponent(typeof(Rigidbody2D))]
    public class PlayerController : MonoBehaviour
    {
        // Converted from Godot pixel values using Pixels Per Unit = 100.
        public const float PixelsPerUnit = 100f;
        public const float Speed = 180f / PixelsPerUnit;          // 1.80 world units/s
        public const float AttackRange = 56f / PixelsPerUnit;     // 0.56 world units
        public const int AttackDamage = 25;

        [SerializeField] private float attackCooldown = 0.4f;

        private Rigidbody2D _rb;
        private Vector2 _moveInput;
        private float _cooldownRemaining;

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _rb.bodyType = RigidbodyType2D.Dynamic;
            _rb.gravityScale = 0f;
            _rb.constraints = RigidbodyConstraints2D.FreezeRotation;
            gameObject.tag = "Player";
        }

        private void Update()
        {
            float x = Input.GetAxisRaw("Horizontal");
            float y = Input.GetAxisRaw("Vertical");
            _moveInput = new Vector2(x, y).normalized;

            if (_cooldownRemaining > 0f)
            {
                _cooldownRemaining = Mathf.Max(_cooldownRemaining - Time.deltaTime, 0f);
            }

            if (Input.GetButtonDown("Attack") && _cooldownRemaining <= 0f)
            {
                PerformAttack();
                _cooldownRemaining = attackCooldown;
            }
        }

        private void FixedUpdate()
        {
            _rb.linearVelocity = _moveInput * Speed;
        }

        private void PerformAttack()
        {
            Collider2D[] hits = Physics2D.OverlapCircleAll(transform.position, AttackRange);
            foreach (Collider2D hit in hits)
            {
                if (!hit.CompareTag("Enemy"))
                {
                    continue;
                }

                Enemy enemy = hit.GetComponent<Enemy>();
                if (enemy != null)
                {
                    enemy.TakeHit(AttackDamage);
                }
            }
        }

        private void OnDrawGizmosSelected()
        {
            Gizmos.color = Color.cyan;
            Gizmos.DrawWireSphere(transform.position, AttackRange);
        }
    }
}
