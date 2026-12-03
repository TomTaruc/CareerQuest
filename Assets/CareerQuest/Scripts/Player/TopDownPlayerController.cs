using CareerQuest.Core;
using UnityEngine;

namespace CareerQuest.Player
{
    /// <summary>
    /// 4-directional top-down movement with Rigidbody2D collisions and crisp 4-dir pixel walk cycles.
    /// </summary>
    [RequireComponent(typeof(Rigidbody2D))]
    [RequireComponent(typeof(SpriteRenderer))]
    public class TopDownPlayerController : MonoBehaviour
    {
        public PlayerInputRouter inputRouter;
        public float moveSpeed = 3.8f;

        // 4 frames per direction (row 0=Down, 1=Up, 2=Left, 3=Right)
        public Sprite[] downFrames;
        public Sprite[] upFrames;
        public Sprite[] leftFrames;
        public Sprite[] rightFrames;

        public Vector2 FacingDirection { get; private set; } = Vector2.down;

        private Rigidbody2D _rb;
        private SpriteRenderer _sr;
        private float _animTimer;
        private int _frameIndex;
        private float _stepTimer;
        private int _facingRow = 0; // 0=Down, 1=Up, 2=Left, 3=Right

        private void Awake()
        {
            _rb = GetComponent<Rigidbody2D>();
            _sr = GetComponent<SpriteRenderer>();
            _rb.gravityScale = 0f;
            _rb.freezeRotation = true;
            _rb.collisionDetectionMode = CollisionDetectionMode2D.Continuous;
        }

        private void FixedUpdate()
        {
            if (inputRouter == null || inputRouter.IsInputLocked)
            {
                _rb.linearVelocity = Vector2.zero;
                return;
            }

            Vector2 move = inputRouter.MoveInput;
            _rb.linearVelocity = move * moveSpeed;
        }

        private void Update()
        {
            if (inputRouter == null || inputRouter.IsInputLocked)
            {
                SetIdleFrame();
                return;
            }

            Vector2 move = inputRouter.MoveInput;
            if (move.sqrMagnitude > 0.01f)
            {
                if (Mathf.Abs(move.x) > Mathf.Abs(move.y))
                {
                    _facingRow = move.x < 0f ? 2 : 3;
                    FacingDirection = move.x < 0f ? Vector2.left : Vector2.right;
                }
                else
                {
                    _facingRow = move.y > 0f ? 1 : 0;
                    FacingDirection = move.y > 0f ? Vector2.up : Vector2.down;
                }

                _animTimer += Time.deltaTime;
                if (_animTimer >= 0.14f)
                {
                    _animTimer = 0f;
                    _frameIndex = (_frameIndex + 1) % 4;
                    ApplyCurrentSprite();
                }

                _stepTimer += Time.deltaTime;
                if (_stepTimer >= 0.30f)
                {
                    _stepTimer = 0f;
                    GuestSessionManager.Instance?.Audio?.PlaySfx("sfx_footstep", 0.3f);
                }
            }
            else
            {
                SetIdleFrame();
            }
        }

        public void TeleportTo(Vector2 worldPos)
        {
            if (_rb != null)
            {
                _rb.linearVelocity = Vector2.zero;
                _rb.position = worldPos;
            }
            transform.position = new Vector3(worldPos.x, worldPos.y, transform.position.z);
        }

        private void SetIdleFrame()
        {
            _animTimer = 0f;
            _stepTimer = 0.25f;
            if (_frameIndex != 0)
            {
                _frameIndex = 0;
                ApplyCurrentSprite();
            }
        }

        private void ApplyCurrentSprite()
        {
            Sprite[] set = _facingRow switch
            {
                1 => upFrames,
                2 => leftFrames,
                3 => rightFrames,
                _ => downFrames
            };
            if (set != null && set.Length > _frameIndex && set[_frameIndex] != null)
            {
                _sr.sprite = set[_frameIndex];
            }
        }
    }
}
