using CareerQuest.Core;
using UnityEngine;

namespace CareerQuest.Player
{
    /// <summary>
    /// Horizontal side-view player movement and pixel-art walk animation for OfficeEntrance.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class SideViewPlayerController : MonoBehaviour
    {
        public PlayerInputRouter inputRouter;
        public float moveSpeed = 3.2f;
        public float minX = -6.4f;
        public float maxX = 6.4f;
        public Sprite[] walkFrames; // 4 frames from player_sideview_sheet

        private SpriteRenderer _sr;
        private float _animTimer;
        private int _frameIndex;
        private float _stepTimer;

        private void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();
        }

        private void Update()
        {
            if (inputRouter == null) return;
            float moveX = inputRouter.MoveInput.x;

            if (Mathf.Abs(moveX) > 0.05f)
            {
                Vector3 pos = transform.position;
                pos.x = Mathf.Clamp(pos.x + moveX * moveSpeed * Time.deltaTime, minX, maxX);
                transform.position = pos;

                _sr.flipX = moveX < 0f;

                _animTimer += Time.deltaTime;
                if (_animTimer >= 0.14f)
                {
                    _animTimer = 0f;
                    _frameIndex = (_frameIndex + 1) % 4;
                    ApplyFrame(_frameIndex);
                }

                _stepTimer += Time.deltaTime;
                if (_stepTimer >= 0.30f)
                {
                    _stepTimer = 0f;
                    GuestSessionManager.Instance?.Audio?.PlaySfx("sfx_footstep", 0.35f);
                }
            }
            else
            {
                _animTimer = 0f;
                _stepTimer = 0.25f;
                if (_frameIndex != 0)
                {
                    _frameIndex = 0;
                    ApplyFrame(0);
                }
            }
        }

        private void ApplyFrame(int idx)
        {
            if (walkFrames != null && walkFrames.Length > idx && walkFrames[idx] != null)
            {
                _sr.sprite = walkFrames[idx];
            }
        }
    }
}
