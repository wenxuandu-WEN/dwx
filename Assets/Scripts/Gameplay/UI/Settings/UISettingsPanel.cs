using System;
using TMPro;
using Unity.BossRoom.Audio;
using Unity.BossRoom.Utils;
using UnityEngine;
using UnityEngine.UI;

namespace Unity.BossRoom.Gameplay.UI
{
    public class UISettingsPanel : MonoBehaviour
    {
        [SerializeField] private Slider m_MasterVolumeSlider;
        [SerializeField] private Slider m_MusicVolumeSlider;
        [SerializeField] private Slider m_AttenuationSlider;

        [SerializeField] private UISettingTab m_SettingsTabBasic;
        [SerializeField] private UISettingTab m_SettingsTabAdvanced;
        [SerializeField] private UISettingTab m_SettingsTabOthers;

        [SerializeField] private TMP_Dropdown m_DropdownSpaceAudio;
        [SerializeField] private TMP_Dropdown m_DropdownRangeAudio;
        [SerializeField] private TMP_Dropdown m_DropdownVoiceBlur;

        public static event Action<float> rangeAudioUpdated;

        private void Start()
        {
            // Note that we initialize the slider BEFORE we listen for changes (so we don't get notified of our own change!)
            m_MasterVolumeSlider.value = ClientPrefs.GetMasterVolume() * 100;
            m_MasterVolumeSlider.onValueChanged.AddListener(OnMasterVolumeSliderChanged);

            // initialize music slider similarly.
            m_MusicVolumeSlider.value = ClientPrefs.GetMusicVolume() * 100;
            m_MusicVolumeSlider.onValueChanged.AddListener(OnMusicVolumeSliderChanged);

            m_AttenuationSlider.value = ClientPrefs.GetAttenuation();
            m_AttenuationSlider.onValueChanged.AddListener(OnAttenuationSliderChanged);

            m_DropdownSpaceAudio.value = ClientPrefs.GetSpaceAudio();
            m_DropdownSpaceAudio.onValueChanged.AddListener(OnSpaceAudioChanged);

            m_DropdownRangeAudio.value = ClientPrefs.GetRangeAudio();
            m_DropdownRangeAudio.onValueChanged.AddListener(OnRangeAudioChanged);

            m_DropdownVoiceBlur.value = ClientPrefs.GetVoiceBlur();
            m_DropdownVoiceBlur.onValueChanged.AddListener(OnVoiceBlurChanged);

            OnClickTabBasic();
        }

        private void OnDisable()
        {
            OnClickTabBasic();
        }

        private void OnDestroy()
        {
            m_MasterVolumeSlider.onValueChanged.RemoveListener(OnMasterVolumeSliderChanged);
            m_MusicVolumeSlider.onValueChanged.RemoveListener(OnMusicVolumeSliderChanged);
            m_AttenuationSlider.onValueChanged.RemoveListener(OnAttenuationSliderChanged);
            m_DropdownSpaceAudio.onValueChanged.RemoveListener(OnSpaceAudioChanged);
            m_DropdownRangeAudio.onValueChanged.RemoveListener(OnRangeAudioChanged);
            m_DropdownVoiceBlur.onValueChanged.RemoveListener(OnVoiceBlurChanged);
        }

        private void OnMasterVolumeSliderChanged(float newValue)
        {
            ClientPrefs.SetMasterVolume(newValue / 100.0f);
            AudioMixerConfigurator.Instance.Configure();
        }

        private void OnMusicVolumeSliderChanged(float newValue)
        {
            ClientPrefs.SetMusicVolume(newValue / 100.0f);
            AudioMixerConfigurator.Instance.Configure();
        }

        public void OnClickTabBasic()
        {
            m_SettingsTabBasic.SetTabActive(true);
            m_SettingsTabAdvanced.SetTabActive(false);
            m_SettingsTabOthers.SetTabActive(false);
        }

        public void OnClickTabAdvanced()
        {
            m_SettingsTabAdvanced.SetTabActive(true);
            m_SettingsTabBasic.SetTabActive(false);
            m_SettingsTabOthers.SetTabActive(false);
        }

        public void OnClickTabOthers()
        {
            m_SettingsTabOthers.SetTabActive(true);
            m_SettingsTabAdvanced.SetTabActive(false);
            m_SettingsTabBasic.SetTabActive(false);
        }

        private void OnAttenuationSliderChanged(float newValue)
        {
            var value = Mathf.Round(newValue * 10.0f) / 10.0f;
            m_AttenuationSlider.value = value;
            ClientPrefs.SetAttenuation(value);

            // todo: handle audio attenuation changed;
            Debug.Log("Attenuation Changed: " + value);
            HelloService.RTCAudioProxy.Instance.SetSpatialAudioAttenuation(value);
        }

        private void OnSpaceAudioChanged(int value)
        {
            ClientPrefs.SetSpaceAudio(value);

            // todo: handle space audio changed;
            if (value == 0)
            {
                rangeAudioUpdated?.Invoke(0);
            }
            else
            {
                rangeAudioUpdated?.Invoke(ClientPrefs.GetRangeAudioDistance());
            }
            Debug.Log("Space Audio Changed: " + (value > 0 ? "Open" : "Close"));
            if (value > 0)
            {
                HelloService.RTCAudioProxy.Instance.EnableSpatialAudio();
            }
            else
            {
                HelloService.RTCAudioProxy.Instance.DisableSpatialAudio();
            }
        }

        private void OnRangeAudioChanged(int value)
        {
            if (value < 0 || value > 2)
            {
                Debug.Log("Invalid value of range audio: " + value);
                return;
            }

            ClientPrefs.SetRangeAudio(value);

            // todo: handle space audio changed;
            rangeAudioUpdated?.Invoke(ClientPrefs.GetRangeAudioDistance());
            Debug.Log("Range Audio Changed: " + value);
            HelloService.RTCAudioProxy.Instance.SetSpatialAudioRecvRange(ClientPrefs.GetRangeAudioDistance());
        }

        private void OnVoiceBlurChanged(int value)
        {
            ClientPrefs.SetVoiceBlur(value);

            // todo: handle voice blur changed;
            Debug.Log("Voice Blur Changed: " + (value > 0 ? "Open" : "Close"));
            HelloService.RTCAudioProxy.Instance.SetSpatialAudioBlur(value > 0);
        }
    }
}
