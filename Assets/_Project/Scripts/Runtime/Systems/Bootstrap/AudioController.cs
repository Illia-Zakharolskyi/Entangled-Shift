using System.Collections;
using UnityEngine;

namespace EntangledShift.Runtime.Bootstrap
{
    public class AudioController : MonoBehaviour
    {
        [SerializeField] private float _minSFXPitch = 0.9f;
        [SerializeField] private float _maxSFXPitch = 1.1f;

        [Header("Outputs")]
        [SerializeField] private AudioSource musicSource;
        [SerializeField] private AudioSource sfxSource;
        [SerializeField] private AudioSource uiSource;

        public static AudioController Instance;
        public bool SFXLooped;
        private Coroutine _sfxLoopRoutine;

        private void Awake()
        {
            if (Instance != null && Instance != this)
            {
                Destroy(gameObject);
                return;
            }
            SFXLooped = false;
            Instance = this;
            DontDestroyOnLoad(gameObject);
        }

        public void PlayMusic(AudioClip clip)
        {
            if (musicSource.clip == clip && musicSource.isPlaying) return;

            musicSource.clip = clip;
            musicSource.loop = true;
            musicSource.Play();
        }

        public void StopMusic()
        {
            if (musicSource.isPlaying) musicSource.Stop();
        }

        public void PlayOneShotSFXSound(AudioClip clip)
        {
            sfxSource.pitch = Random.Range(_minSFXPitch, _maxSFXPitch);
            sfxSource.PlayOneShot(clip);
        }

        public void PlayOneShotUISound(AudioClip clip)
        {
            uiSource.PlayOneShot(clip);
        }

        public void PlaySFXLoop(AudioClip clip, float delay = 0f)
        {
            if (SFXLooped || clip == null) return;
            SFXLooped = true;
            _sfxLoopRoutine = StartCoroutine(SFXLoopRoutine(clip, delay));
        }

        private IEnumerator SFXLoopRoutine(AudioClip clip, float delay)
        {
            sfxSource.clip = clip;
            sfxSource.loop = false; //the repeat is done by this routine, so there can be a pause between repeats

            while (true)
            {
                float pitch = Random.Range(_minSFXPitch, _maxSFXPitch);
                sfxSource.pitch = pitch;
                sfxSource.Play();

                //the real playback time depends on the pitch
                yield return new WaitForSeconds(clip.length / Mathf.Max(Mathf.Abs(pitch), 0.01f) + delay);
            }
        }

        public void StopSFXLoop()
        {
            if (!SFXLooped) return;
            SFXLooped = false;

            if (_sfxLoopRoutine != null)
            {
                StopCoroutine(_sfxLoopRoutine);
                _sfxLoopRoutine = null;
            }
        }

        private void OnEnable()
        {
            StopSFXLoop();
        }
    }
}