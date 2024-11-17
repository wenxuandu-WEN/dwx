using System;
using TMPro;
using Unity.BossRoom.Utils;
using UnityEngine;
using UnityEngine.UI;

namespace Unity.BossRoom.Gameplay.UI
{
    public class PerfMonitorSwitch : MonoBehaviour
    {
        [SerializeField] private TMP_Dropdown dropdown;
        [SerializeField] private GameObject perfMonitor;

        private void Start()
        {
            if (perfMonitor)
            {
                dropdown.value = perfMonitor.activeSelf ? 1 : 0;
            }
            dropdown.onValueChanged.AddListener(OnDropdownValueChanged);
        }

        private void OnDestroy()
        {
            dropdown.onValueChanged.RemoveListener(OnDropdownValueChanged);
        }

        private void OnDropdownValueChanged(int value)
        {
            if (perfMonitor)
            {
                perfMonitor.SetActive(value > 0);
            }
        }
    }
}
