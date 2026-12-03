using UnityEngine;

namespace CareerQuest.Interaction
{
    /// <summary>
    /// Subtle 2-frame pixel-art breathing idle animation for employer NPCs.
    /// </summary>
    [RequireComponent(typeof(SpriteRenderer))]
    public class NpcIdleAnimator : MonoBehaviour
    {
        public Sprite frameA;
        public Sprite frameB;
        public float intervalSeconds = 0.65f;

        private SpriteRenderer _sr;
        private float _timer;
        private bool _toggle;

        private void Awake()
        {
            _sr = GetComponent<SpriteRenderer>();
            _timer = Random.Range(0f, intervalSeconds);
        }

        private void Update()
        {
            if (frameA == null || frameB == null) return;
            _timer += Time.deltaTime;
            if (_timer >= intervalSeconds)
            {
                _timer = 0f;
                _toggle = !_toggle;
                _sr.sprite = _toggle ? frameB : frameA;
            }
        }
    }

    /// <summary>
    /// Gentle ambient horizontal cloud drift in the side-view Office Entrance scene.
    /// </summary>
    public class CloudDrifter : MonoBehaviour
    {
        public float speed = 0.18f;
        public float wrapMinX = -9.5f;
        public float wrapMaxX = 9.5f;

        private void Update()
        {
            Vector3 p = transform.position;
            p.x += speed * Time.deltaTime;
            if (p.x > wrapMaxX) p.x = wrapMinX;
            transform.position = p;
        }
    }
}
