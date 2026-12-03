using CareerQuest.Player;
using UnityEngine;

namespace CareerQuest.UI
{
    /// <summary>
    /// Responsive top-down lobby camera (Section 10.3):
    /// - On desktop / wide landscape (aspect >= 1.5), frames the full Career Fair Lobby cleanly.
    /// - On narrow / mobile portrait viewports, follows the player clamped within lobby bounds
    ///   so the player never disappears off-screen and no outside-map void is exposed.
    /// </summary>
    [RequireComponent(typeof(Camera))]
    public class ResponsiveLobbyCamera : MonoBehaviour
    {
        public float desktopOrthoSize = 4.55f;
        public float mobileOrthoSize = 5.4f;
        public Vector2 worldMin = new Vector2(-7.8f, -4.7f);
        public Vector2 worldMax = new Vector2(7.8f, 4.1f);

        private Camera _cam;
        private TopDownPlayerController _player;

        private void Awake()
        {
            _cam = GetComponent<Camera>();
        }

        private void LateUpdate()
        {
            if (_cam == null) return;
            if (_player == null)
            {
                _player = FindFirstObjectByType<TopDownPlayerController>();
            }

            float aspect = _cam.aspect;
            if (aspect >= 1.45f)
            {
                _cam.orthographicSize = desktopOrthoSize;
                transform.position = new Vector3(0f, -0.25f, -10f);
                return;
            }

            // Narrow / portrait viewport: follow player clamped strictly to lobby bounds
            _cam.orthographicSize = mobileOrthoSize;
            float halfH = _cam.orthographicSize;
            float halfW = halfH * aspect;

            Vector3 target = _player != null ? _player.transform.position : Vector3.zero;
            float minX = worldMin.x + halfW;
            float maxX = worldMax.x - halfW;
            float minY = worldMin.y + halfH;
            float maxY = worldMax.y - halfH;

            float cx = minX <= maxX ? Mathf.Clamp(target.x, minX, maxX) : 0f;
            float cy = minY <= maxY ? Mathf.Clamp(target.y, minY, maxY) : -0.25f;
            transform.position = new Vector3(cx, cy, -10f);
        }
    }
}
