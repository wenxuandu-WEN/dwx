using System.Collections.Generic;
using Unity.BossRoom.Audio;
using Unity.BossRoom.Utils;
using UnityEngine;
using UnityEngine.UI;
using System;

namespace Unity.BossRoom.Gameplay.UI
{
    public class UISettingsToggleGroup : MonoBehaviour
    {
        [SerializeField]
        private List<Toggle> m_Toggles;

        public Action<int> ToggleGroupChanged;

        public void Start()
        {
            for (var i = 0; i < m_Toggles.Count; i++)
            {
                var j = i;
                m_Toggles[i].onValueChanged.AddListener(delegate { OnToggleChanged(m_Toggles[j], j); });
            }
        }

        public void SetSelectedToggle(int index)
        {
            if (index >= 0 && index < m_Toggles.Count)
            {
                m_Toggles[index].isOn = true;
            }
        }
        
        private void OnToggleChanged(Toggle toggle, int index)
        {
            if (toggle.isOn)
            {
                ToggleGroupChanged.Invoke(index);
            }
        }
    }
}
