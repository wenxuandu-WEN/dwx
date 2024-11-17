using UnityEngine;

namespace Unity.BossRoom.Utils
{
    /// <summary>
    /// Singleton class which saves/loads local-client settings.
    /// (This is just a wrapper around the PlayerPrefs system,
    /// so that all the calls are in the same place.)
    /// </summary>
    public static class ClientPrefs
    {
        private const string k_MasterVolumeKey = "MasterVolume";
        private const string k_MusicVolumeKey = "MusicVolume";
        private const string k_AvailableProfilesKey = "AvailableProfiles";
        private const string k_AudioAttenuationKey = "AudioAttenuation";
        private const string k_SpaceAudioKey = "AudioSpace";
        private const string k_RangeAudioKey = "AudioRange";
        private const string k_VoiceBlurKey = "AudioBlur";
        private const string k_MicrophoneKey = "MicrophoneState";
        private const string k_ReceiverKey = "ReceiverState";

        private const float k_DefaultMasterVolume = 0.5f;
        private const float k_DefaultMusicVolume = 0.1f;
        private const float k_DefaultAttenuation = 0.1f;
        private const int k_DefaultSpaceAudio = 1;
        private const int k_DefaultRangeAudio = 0;
        private const int k_DefaultVoiceBlur = 0;
        private const int k_DefaultMicrophoneState = 0;
        private const int k_DefaultReceiverState = 1;

        private static float[] s_RangeAudioDistances = { 5f, 10f, 15f }; 

        public static float GetMasterVolume()
        {
            return PlayerPrefs.GetFloat(k_MasterVolumeKey, k_DefaultMasterVolume);
        }

        public static void SetMasterVolume(float volume)
        {
            PlayerPrefs.SetFloat(k_MasterVolumeKey, volume);
        }

        public static float GetMusicVolume()
        {
            return PlayerPrefs.GetFloat(k_MusicVolumeKey, k_DefaultMusicVolume);
        }

        public static void SetMusicVolume(float volume)
        {
            PlayerPrefs.SetFloat(k_MusicVolumeKey, volume);
        }

        public static string GetAvailableProfiles()
        {
            return PlayerPrefs.GetString(k_AvailableProfilesKey, "");
        }

        public static void SetAvailableProfiles(string availableProfiles)
        {
            PlayerPrefs.SetString(k_AvailableProfilesKey, availableProfiles);
        }

        public static float GetAttenuation()
        {
            return PlayerPrefs.GetFloat(k_AudioAttenuationKey, k_DefaultAttenuation);
        }

        public static void SetAttenuation(float value)
        {
            PlayerPrefs.SetFloat(k_AudioAttenuationKey, value);
        }

        public static int GetSpaceAudio()
        {
            return PlayerPrefs.GetInt(k_SpaceAudioKey, k_DefaultSpaceAudio);
        }

        public static void SetSpaceAudio(int value)
        {
            PlayerPrefs.SetInt(k_SpaceAudioKey, value);
        }

        public static int GetRangeAudio()
        {
            return PlayerPrefs.GetInt(k_RangeAudioKey, k_DefaultRangeAudio);
        }

        public static void SetRangeAudio(int value)
        {
            PlayerPrefs.SetInt(k_RangeAudioKey, value);
        }

        public static int GetVoiceBlur()
        {
            return PlayerPrefs.GetInt(k_VoiceBlurKey, k_DefaultVoiceBlur);
        }

        public static void SetVoiceBlur(int value)
        {
            PlayerPrefs.SetInt(k_VoiceBlurKey, value);
        }

        public static int GetMicrophoneState()
        {
            return PlayerPrefs.GetInt(k_MicrophoneKey, k_DefaultMicrophoneState);
        }
        
        public static void SetMicrophoneState(int value)
        {
            PlayerPrefs.SetInt(k_MicrophoneKey, value);
        }
        
        public static int GetReceiverState()
        {
            return PlayerPrefs.GetInt(k_ReceiverKey, k_DefaultReceiverState);
        }
        
        public static void SetReceiverState(int value)
        {
            PlayerPrefs.SetInt(k_ReceiverKey, value);
        }

        public static float GetRangeAudioDistance()
        {
            var index = GetRangeAudio();
            index = index >= s_RangeAudioDistances.Length ? 0 : index;
            return s_RangeAudioDistances[index];
        }
    }
}
