using TMPro;
using UnityEngine;
using UnityEngine.Audio;
using UnityEngine.UI;

namespace EntangledShift.Runtime.UI.Settings
{
    public class SettingsManager : MonoBehaviour
    {
        [Header("Audio Panel References")]
        [SerializeField] private AudioMixer mainMixer;
        [SerializeField] private Slider masterVolumeSlider;
        [SerializeField] private Slider sfxVolumeSlider;
        [SerializeField] private Slider musicVolumeSlider;
        [SerializeField] private Slider uiVolumeSlider;

        [Header("Gameplay Panel References")]
        [SerializeField] private TMP_Text _fovText;
        [SerializeField] private Slider _fovSlider;
        [SerializeField] private Camera _camera;

        [Header("Panel References")]
        [SerializeField] private GameObject _audioPanel;
        [SerializeField] private GameObject _gameplayPanel;

        private const string MasterVolKey = "Master";
        private const string SFXVolKey = "SFX";
        private const string musicVolKey = "Music";
        private const string UIVolKey = "UI";
        private const string FOVKey = "FOV";

        private GameObject _activePanel;

        void Awake()
        {
            _audioPanel.SetActive(false);
        }

        private void OnEnable()
        {
            if (_activePanel) _activePanel.SetActive(false);

            InitAudioPanel();
            InitGameplayPanel();
        }

        private void InitAudioPanel()
        {
            float savedMasterVolume = PlayerPrefs.GetFloat(MasterVolKey, 0.5f);
            float savedSFXVolume = PlayerPrefs.GetFloat(SFXVolKey, 0.8f);
            float savedMusicVolume = PlayerPrefs.GetFloat(musicVolKey, 0.4f);
            float savedUIVolume = PlayerPrefs.GetFloat(UIVolKey, 0.4f);

            masterVolumeSlider.value = savedMasterVolume;
            sfxVolumeSlider.value = savedSFXVolume;
            musicVolumeSlider.value = savedMusicVolume;
            uiVolumeSlider.value = savedUIVolume;

            ApplyVolume(MasterVolKey, savedMasterVolume);
            ApplyVolume(SFXVolKey, savedSFXVolume);
            ApplyVolume(musicVolKey, savedMusicVolume);
            ApplyVolume(UIVolKey, savedUIVolume);

            masterVolumeSlider.onValueChanged.AddListener(SetMasterVolume);
            sfxVolumeSlider.onValueChanged.AddListener(SetSFXVolume);
            musicVolumeSlider.onValueChanged.AddListener(SetMusicVolume);
            uiVolumeSlider.onValueChanged.AddListener(SetUIVolume);
        }

        private void InitGameplayPanel()
        {
            float savedFOV = PlayerPrefs.GetFloat(FOVKey, 60f);

            _fovText.text = savedFOV.ToString();
            _fovSlider.value = savedFOV;
        }

        private void OnDisable()
        {
            masterVolumeSlider.onValueChanged.RemoveListener(SetMasterVolume);

            PlayerPrefs.Save();
        }

        public void SetMasterVolume(float volume)
        {
            ApplyVolume(MasterVolKey, volume);
            PlayerPrefs.SetFloat(MasterVolKey, volume);
        }

        public void SetSFXVolume(float volume)
        {
            ApplyVolume(SFXVolKey, volume);
            PlayerPrefs.SetFloat(SFXVolKey, volume);
        }

        public void SetMusicVolume(float volume)
        {
            ApplyVolume(musicVolKey, volume);
            PlayerPrefs.SetFloat(musicVolKey, volume);
        }

        public void SetUIVolume(float volume)
        {
            ApplyVolume(UIVolKey, volume);
            PlayerPrefs.SetFloat(UIVolKey, volume);
        }

        private void ApplyVolume(string parameterName, float volume)
        {
            float dbValue = Mathf.Log10(Mathf.Max(0.0001f, volume)) * 20;
            Debug.Log($"Намагаємось встановити {parameterName} на {dbValue} dB (значення слайдера: {volume})");
            mainMixer.SetFloat(parameterName, dbValue);

            bool result = mainMixer.SetFloat(parameterName, dbValue);
            if (!result)
            {
                Debug.LogError($"ПОМИЛКА: Не вдалося знайти параметр {parameterName} у міксері! Перевірте Exposed Parameters.");
            }
        }

        public void ToggleAudio()
        {
            if (_activePanel == _audioPanel)
            {
                _activePanel = null;
                _audioPanel.SetActive(false);
                return;
            }
            _audioPanel.SetActive(true);
            if (_activePanel) _activePanel.SetActive(false);
            _activePanel = _audioPanel;
        }

        public void ToggleGameplay()
        {
            if (_activePanel == _gameplayPanel)
            {
                _activePanel = null;
                _gameplayPanel.SetActive(false);
            }

            _gameplayPanel.SetActive(true);
            if (_activePanel) _activePanel.SetActive(false);
            _activePanel = _gameplayPanel;
        }

        public void OnFOVChange(float newFOV)
        {
            PlayerPrefs.SetFloat(FOVKey, newFOV);
            _camera.fieldOfView = newFOV;
            _fovText.text = newFOV.ToString();
        }
    }
}
