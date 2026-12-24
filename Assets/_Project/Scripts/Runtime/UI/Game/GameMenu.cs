using EntangledShift.Runtime.Bootstrap;
using UnityEngine;
using UnityEngine.Audio;

namespace EntangledShift.Runtime.UI.Game
{
    public class GameMenu : MonoBehaviour
    {
        [Header("Refs")]
        [SerializeField] private AudioClip _backgroundMusic;
        [SerializeField] private AudioMixer _mainMixer;
        [SerializeField] private Camera _camera;

        private const string MasterVolKey = "Master";
        private const string SFXVolKey = "SFX";
        private const string musicVolKey = "Music";
        private const string FOVKey = "FOV";

        private void Start()
        {
            if (_mainMixer != null) InitAudioSettings();
            if (_camera != null) InitGameplaySettings();
        }

        private void InitAudioSettings()
        {
            float savedMasterVolume = PlayerPrefs.GetFloat(MasterVolKey, 0.5f);
            float masterDb = Mathf.Log10(Mathf.Max(0.0001f, savedMasterVolume)) * 20;

            float savedSFXVolume = PlayerPrefs.GetFloat(SFXVolKey, 0.8f);
            float sfxDb = Mathf.Log10(Mathf.Max(0.0001f, savedSFXVolume)) * 20;

            float savedMusicVolume = PlayerPrefs.GetFloat(musicVolKey, 0.4f);
            float musicDb = Mathf.Log10(Mathf.Max(0.0001f, savedMusicVolume)) * 20;

            _mainMixer.SetFloat(MasterVolKey, masterDb);
            _mainMixer.SetFloat(SFXVolKey, sfxDb);
            _mainMixer.SetFloat(musicVolKey, musicDb);
        }

        private void InitGameplaySettings()
        {
            float savedFOV = PlayerPrefs.GetFloat(FOVKey, 60f);
            _camera.fieldOfView = savedFOV;
        }

        private void OnEnable()
        {
            if (_backgroundMusic != null)
            {
                AudioController.Instance.PlayMusic(_backgroundMusic);
            }
        }

        private void OnDisable()
        {
            if (_backgroundMusic != null)
            {
                AudioController.Instance.StopMusic();
            }
        }
    }
}