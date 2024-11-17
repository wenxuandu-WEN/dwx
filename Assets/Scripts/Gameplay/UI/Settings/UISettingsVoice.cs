using TMPro;
using Unity.BossRoom.Utils;
using UnityEngine;

namespace Unity.BossRoom.Gameplay.UI
{
    public class UISettingsVoice : MonoBehaviour
    {
        [SerializeField] private TMP_Dropdown m_DropdownMicrophone;
        [SerializeField] private TMP_Dropdown m_DropdownReceiver;

        private void Start()
        {
            m_DropdownMicrophone.value = ClientPrefs.GetMicrophoneState();
            m_DropdownMicrophone.onValueChanged.AddListener(OnMicrophoneChanged);
            

            m_DropdownReceiver.onValueChanged.AddListener(OnReceiverChanged);
            m_DropdownReceiver.value = ClientPrefs.GetReceiverState();
        }

        private void OnMicrophoneChanged(int index)
        {
            ClientPrefs.SetMicrophoneState(index);

            // todo: handle microphone off/on
            HelloService.RTCAudioProxy.Instance.EnableMicrophone(index == 1);
        }
        
        private void OnReceiverChanged(int index)
        {
            ClientPrefs.SetReceiverState(index);

            // todo: handle receiver off/on
            HelloService.RTCAudioProxy.Instance.EnableRemoteAudio(index == 1);
        }
    }
}
