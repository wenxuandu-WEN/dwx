using TMPro;
using UnityEngine;

namespace Unity.BossRoom.Gameplay.UI
{
    public class QualityController : MonoBehaviour
    {
        [SerializeField] private TMP_Dropdown m_Dropdown;
        
        private void Start()
        {
            var level = QualitySettings.GetQualityLevel();
            if (level >= m_Dropdown.options.Count)
            {
                m_Dropdown.value = 0;
                QualitySettings.SetQualityLevel(0);
            }
            else
            {
                m_Dropdown.value  = level;
            }
            m_Dropdown.onValueChanged.AddListener(OnQualityChanged);
        }

        private void OnQualityChanged(int value)
        {
            var maxLevels = QualitySettings.names.Length - 1;

            if (value <= maxLevels)
            {
                QualitySettings.SetQualityLevel(value);
            }
            else
            {
                QualitySettings.SetQualityLevel(maxLevels);
            }
        }
    }
}
