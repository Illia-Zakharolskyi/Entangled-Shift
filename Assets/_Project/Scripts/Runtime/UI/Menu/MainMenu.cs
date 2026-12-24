using UnityEngine;
using UnityEngine.Audio;

namespace EntangledShift
{
    public class MainMenu : MonoBehaviour
    {
        [SerializeField] private AudioMixer mainMixer;

        private const string MasterVolKey = "Master";
        private const string SFXVolKey = "SFX";
        private const string musicVolKey = "Music";
        private const string UIVolKey = "UI";

        private void OnEnable()
        {
            float savedMasterVolume = PlayerPrefs.GetFloat(MasterVolKey, 0.5f);
            float savedSFXVolume = PlayerPrefs.GetFloat(SFXVolKey, 0.8f);
            float savedMusicVolume = PlayerPrefs.GetFloat(musicVolKey, 0.4f);
            float savedUIVolume = PlayerPrefs.GetFloat(UIVolKey, 0.4f);

            ApplyVolume(MasterVolKey, savedMasterVolume);
            ApplyVolume(SFXVolKey, savedSFXVolume);
            ApplyVolume(musicVolKey, savedMusicVolume);
            ApplyVolume(UIVolKey, savedUIVolume);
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
    }
}
