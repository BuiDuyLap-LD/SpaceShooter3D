using UnityEngine;

namespace SpaceShooter3D.Core
{
    /// <summary>
    /// Procedural WebGL-friendly sci-fi sound synthesizer using AudioClip.Create.
    /// </summary>
    public class SpaceAudio : MonoBehaviour
    {
        public static SpaceAudio Instance { get; private set; }

        [Header("Background Music")]
        [SerializeField] private AudioClip menuBgmClip;
        [SerializeField] private AudioClip combatBgmClip;
        [SerializeField] private float menuBgmVolume = 0.28f;
        [SerializeField] private float combatBgmVolume = 0.16f;

        private AudioSource _source;
        private AudioSource _bgmSource;
        private bool _isCombatBgm;
        private AudioClip _laserClip;
        private AudioClip _hitClip;
        private AudioClip _explosionClip;
        private AudioClip _pickupClip;
        private AudioClip _empClip;
        private AudioClip _levelUpClip;
        private AudioClip _warningClip;

        private float _lastLaserTime;
        private const string MutePrefKey = "SS3D_AudioMuted";

        public bool IsMuted { get; private set; }

        public void ToggleMute()
        {
            IsMuted = !IsMuted;
            PlayerPrefs.SetInt(MutePrefKey, IsMuted ? 1 : 0);
            PlayerPrefs.Save();
            if (_source != null) _source.mute = IsMuted;
            if (_bgmSource != null) _bgmSource.mute = IsMuted;
        }

        public void SetBgmClips(AudioClip menuClip, AudioClip combatClip)
        {
            menuBgmClip = menuClip;
            combatBgmClip = combatClip;
        }

        public void SetCombatBgm(bool inCombat)
        {
            if (_bgmSource == null) return;
            _isCombatBgm = inCombat;
            AudioClip target = inCombat ? combatBgmClip : menuBgmClip;
            float targetVol = inCombat ? combatBgmVolume : menuBgmVolume;

            if (target == null) return;
            if (_bgmSource.clip != target)
            {
                _bgmSource.clip = target;
                _bgmSource.Play();
            }
            _bgmSource.volume = targetVol;
        }

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;
            IsMuted = PlayerPrefs.GetInt(MutePrefKey, 0) == 1;
            _source = gameObject.AddComponent<AudioSource>();
            _source.playOnAwake = false;
            _source.volume = 0.45f;
            _source.mute = IsMuted;

            _bgmSource = gameObject.AddComponent<AudioSource>();
            _bgmSource.playOnAwake = false;
            _bgmSource.loop = true;
            _bgmSource.mute = IsMuted;
            SetCombatBgm(false);

            _laserClip = BuildSweep("SFX_Laser", 0.08f, 880f, 320f, 0.16f);
            _hitClip = BuildSweep("SFX_Hit", 0.05f, 240f, 110f, 0.14f);
            _explosionClip = BuildNoise("SFX_Explosion", 0.28f, 0.30f);
            _pickupClip = BuildSweep("SFX_Pickup", 0.09f, 660f, 1180f, 0.18f);
            _empClip = BuildSweep("SFX_EMP", 0.35f, 520f, 95f, 0.32f);
            _levelUpClip = BuildSweep("SFX_LevelUp", 0.30f, 440f, 1320f, 0.28f);
            _warningClip = BuildSweep("SFX_Warning", 0.40f, 310f, 220f, 0.28f);
        }

        private void OnDestroy()
        {
            if (Instance == this) Instance = null;
        }

        public void PlayLaser()
        {
            if (Time.unscaledTime - _lastLaserTime < 0.06f) return;
            _lastLaserTime = Time.unscaledTime;
            _source.PlayOneShot(_laserClip, 0.35f);
        }

        public void PlayHit() => _source.PlayOneShot(_hitClip, 0.35f);
        public void PlayExplosion() => _source.PlayOneShot(_explosionClip, 0.65f);
        public void PlayPickup() => _source.PlayOneShot(_pickupClip, 0.45f);
        public void PlayEmp() => _source.PlayOneShot(_empClip, 0.75f);
        public void PlayLevelUp() => _source.PlayOneShot(_levelUpClip, 0.7f);
        public void PlayWarning() => _source.PlayOneShot(_warningClip, 0.7f);

        private static AudioClip BuildSweep(string name, float duration, float startHz, float endHz, float amp)
        {
            const int sr = 22050;
            int samples = Mathf.Max(1, Mathf.FloorToInt(sr * duration));
            float[] data = new float[samples];
            float phase = 0f;
            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / samples;
                float freq = Mathf.Lerp(startHz, endHz, t);
                phase += (2f * Mathf.PI * freq) / sr;
                float env = 1f - t;
                data[i] = Mathf.Sin(phase) * env * amp;
            }
            AudioClip clip = AudioClip.Create(name, samples, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }

        private static AudioClip BuildNoise(string name, float duration, float amp)
        {
            const int sr = 22050;
            int samples = Mathf.Max(1, Mathf.FloorToInt(sr * duration));
            float[] data = new float[samples];
            for (int i = 0; i < samples; i++)
            {
                float t = (float)i / samples;
                float env = (1f - t) * (1f - t);
                data[i] = (Random.value * 2f - 1f) * env * amp;
            }
            AudioClip clip = AudioClip.Create(name, samples, 1, sr, false);
            clip.SetData(data, 0);
            return clip;
        }
    }
}
