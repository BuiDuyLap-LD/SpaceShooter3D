using SpaceShooter3D.Core;
using SpaceShooter3D.VFX;
using TMPro;
using UnityEngine;

namespace SpaceShooter3D.Progression
{
    /// <summary>
    /// Emerald XP energy orb dropped by enemies: glowing crystal core,
    /// subtle pulse, and a crisp "XP" billboard badge so players recognize it at a glance.
    /// </summary>
    public class XpGem : MonoBehaviour
    {
        [SerializeField] private int xpValue = 1;
        [SerializeField] private float driftSpeed = 2.2f;
        [SerializeField] private float magnetRadius = 3.8f;
        [SerializeField] private float magnetSpeed = 12f;

        private Transform _player;
        private Transform _visual;
        private Transform _labelTr;
        private Camera _cam;
        private Vector3 _baseVisualScale = new Vector3(0.22f, 0.36f, 0.22f);

        public void SetValue(int value) => xpValue = value;

        private void Start()
        {
            var playerObj = GameObject.FindGameObjectWithTag("Player");
            if (playerObj != null) _player = playerObj.transform;
            _cam = Camera.main;

            _visual = transform.Find("VisualModel");
            if (_visual != null)
            {
                _visual.localScale = _baseVisualScale;
            }

            // World-space "XP" badge facing camera (create with RectTransform upfront so Transform isn't replaced)
            var labelGo = new GameObject("XpLabel", typeof(RectTransform), typeof(TextMeshPro));
            labelGo.transform.SetParent(transform, false);
            var labelRt = labelGo.GetComponent<RectTransform>();
            labelRt.localPosition = new Vector3(0f, 0.45f, 0f);
            labelRt.sizeDelta = new Vector2(1.8f, 0.7f);
            _labelTr = labelRt;

            var tmp = labelGo.GetComponent<TextMeshPro>();
            tmp.text = "XP";
            tmp.fontSize = 3.8f;
            tmp.fontStyle = FontStyles.Bold;
            tmp.color = Color.Lerp(Palette.XpGem, Color.white, 0.6f);
            tmp.alignment = TextAlignmentOptions.Center;

            if (_cam != null)
                _labelTr.rotation = _cam.transform.rotation;
        }

        private void Update()
        {
            if (_visual != null)
            {
                _visual.Rotate(0f, 160f * Time.deltaTime, 0f, Space.World);
                float pulse = 1f + Mathf.Sin(Time.time * 7f) * 0.12f;
                _visual.localScale = _baseVisualScale * pulse;
            }
            if (_labelTr != null && _cam != null)
            {
                _labelTr.rotation = _cam.transform.rotation;
            }

            if (_player != null)
            {
                float effectiveMagnet = magnetRadius * PlayerProfile.GetMagnetRangeMultiplier();
                float dist = Vector3.Distance(transform.position, _player.position);
                if (dist <= effectiveMagnet)
                {
                    transform.position = Vector3.MoveTowards(transform.position, _player.position, magnetSpeed * Time.deltaTime);
                    if (dist < 0.65f)
                    {
                        GameLoop.Instance?.AddXp(xpValue);
                        GameLoop.Instance?.AddScore(10);
                        SpaceAudio.Instance?.PlayPickup();
                        FloatingTextVfx.Spawn(transform.position, $"+{xpValue} XP", Palette.XpGem, 4.4f, 0.5f);
                        Destroy(gameObject);
                    }
                    return;
                }
            }

            transform.position += Vector3.back * (driftSpeed * Time.deltaTime);
            if (transform.position.z < -12f)
                Destroy(gameObject);
        }
    }
}
