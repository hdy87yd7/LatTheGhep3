using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace LatTheGhep3
{
    public class AudioManager : MonoBehaviour
    {
        private const string MutePrefKey = "LatTheGhep3_Muted";

        public static AudioManager Instance { get; private set; }

        [Header("Background Music")]
        public AudioClip bgmClip;
        [Range(0f, 1f)] public float bgmVolume = 0.34f;

        [Header("Sound Effects")]
        public AudioClip clickClip;
        public AudioClip flipUpClip;
        public AudioClip flipDownClip;
        public AudioClip holdChargeClip;
        public AudioClip takeCardClip;
        public AudioClip trayLandClip;
        public AudioClip match3Clip;
        public AudioClip trayWarningClip;
        public AudioClip timeTickClip;
        public AudioClip wiggleClip;
        public AudioClip winClip;
        public AudioClip loseClip;
        [Range(0f, 1f)] public float sfxVolume = 0.85f;

        [Header("Sound Toggle UI (Optional)")]
        public Image[] soundIconImages;
        public GameObject[] soundMuteSlashes;
        public Text pauseSoundLabel;

        private AudioSource _bgmSource;
        private AudioSource _sfxSource;
        private AudioSource _holdSource;

        private float _bgmDuckTarget = 1f;
        private float _bgmDuckCurrent = 1f;
        private bool _isMuted;

        public bool IsMuted => _isMuted;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            Instance = this;

            _bgmSource = gameObject.AddComponent<AudioSource>();
            _bgmSource.loop = true;
            _bgmSource.playOnAwake = false;
            _bgmSource.spatialBlend = 0f;
            _bgmSource.clip = bgmClip;

            _sfxSource = gameObject.AddComponent<AudioSource>();
            _sfxSource.loop = false;
            _sfxSource.playOnAwake = false;
            _sfxSource.spatialBlend = 0f;

            _holdSource = gameObject.AddComponent<AudioSource>();
            _holdSource.loop = false;
            _holdSource.playOnAwake = false;
            _holdSource.spatialBlend = 0f;
            _holdSource.clip = holdChargeClip;

            _isMuted = PlayerPrefs.GetInt(MutePrefKey, 0) == 1;
            ApplyMuteState();

            if (bgmClip != null)
            {
                _bgmSource.volume = _isMuted ? 0f : bgmVolume * _bgmDuckCurrent;
                _bgmSource.Play();
            }
        }

        private void Update()
        {
            if (_bgmSource == null) return;
            _bgmDuckCurrent = Mathf.Lerp(_bgmDuckCurrent, _bgmDuckTarget, Time.unscaledDeltaTime * 5f);
            _bgmSource.volume = _isMuted ? 0f : (bgmVolume * _bgmDuckCurrent);
        }

        public void ToggleMute()
        {
            _isMuted = !_isMuted;
            PlayerPrefs.SetInt(MutePrefKey, _isMuted ? 1 : 0);
            PlayerPrefs.Save();
            ApplyMuteState();
            if (!_isMuted)
            {
                PlayClick();
                if (!_bgmSource.isPlaying && bgmClip != null) _bgmSource.Play();
            }
        }

        private void ApplyMuteState()
        {
            if (_bgmSource != null) _bgmSource.mute = _isMuted;
            if (_sfxSource != null) _sfxSource.mute = _isMuted;
            if (_holdSource != null)
            {
                _holdSource.mute = _isMuted;
                if (_isMuted && _holdSource.isPlaying) _holdSource.Stop();
            }

            if (soundIconImages != null)
            {
                for (int i = 0; i < soundIconImages.Length; i++)
                {
                    if (soundIconImages[i] != null)
                        soundIconImages[i].color = _isMuted ? new Color(0.62f, 0.50f, 0.50f, 0.90f) : Color.white;
                }
            }
            if (soundMuteSlashes != null)
            {
                for (int i = 0; i < soundMuteSlashes.Length; i++)
                {
                    if (soundMuteSlashes[i] != null)
                        soundMuteSlashes[i].SetActive(_isMuted);
                }
            }
            if (pauseSoundLabel != null)
            {
                pauseSoundLabel.text = _isMuted ? "ÂM THANH: TẮT" : "ÂM THANH: BẬT";
            }
        }

        public void SetBgmDuck(float multiplier)
        {
            _bgmDuckTarget = Mathf.Clamp01(multiplier);
        }

        public void PlayClick() => PlayOneShot(clickClip, 0.85f);
        public void PlayFlipUp() => PlayOneShot(flipUpClip, 0.95f);
        public void PlayFlipDown() => PlayOneShot(flipDownClip, 0.72f);
        public void PlayTakeCard() => PlayOneShot(takeCardClip, 0.95f);
        public void PlayTrayLand() => PlayOneShot(trayLandClip, 0.75f);
        public void PlayMatch3() => PlayOneShot(match3Clip, 1.0f);
        public void PlayTrayWarning() => PlayOneShot(trayWarningClip, 0.85f);
        public void PlayTimeTick() => PlayOneShot(timeTickClip, 0.65f);
        public void PlayWiggle() => PlayOneShot(wiggleClip, 0.75f);
        public void PlayWin() => PlayOneShot(winClip, 1.0f);
        public void PlayLose() => PlayOneShot(loseClip, 0.95f);

        public void StartHoldCharge()
        {
            if (_isMuted || _holdSource == null || holdChargeClip == null) return;
            _holdSource.Stop();
            _holdSource.clip = holdChargeClip;
            _holdSource.pitch = 1.0f;
            _holdSource.volume = sfxVolume * 0.70f;
            _holdSource.Play();
        }

        public void UpdateHoldCharge(float progress)
        {
            if (_holdSource == null || !_holdSource.isPlaying) return;
            _holdSource.pitch = Mathf.Lerp(0.95f, 1.25f, Mathf.Clamp01(progress));
        }

        public void StopHoldCharge()
        {
            if (_holdSource != null && _holdSource.isPlaying)
                _holdSource.Stop();
        }

        private void PlayOneShot(AudioClip clip, float volumeScale)
        {
            if (_isMuted || _sfxSource == null || clip == null) return;
            _sfxSource.PlayOneShot(clip, sfxVolume * volumeScale);
        }
    }
}
