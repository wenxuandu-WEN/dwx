using UnityEngine;
using UnityEngine.UI;

namespace Unity.BossRoom.Gameplay.UI
{
    public class UISettingTab : MonoBehaviour
    {
        [SerializeField] UITinter m_TabHighlight;
        [SerializeField] UITinter m_TabBlocker;
        [SerializeField] private GameObject m_SettingsPanel;
        private Image m_PanelImage;

        private void Awake()
        {
            m_PanelImage = GetComponent<Image>();
        }

        public void SetTabActive(bool active)
        {
            m_TabHighlight.SetToColor(active ? 1 : 0);
            m_TabBlocker.SetToColor(active ? 1 : 0);
            m_SettingsPanel.SetActive(active);
            var currentColor = m_PanelImage.color;
            currentColor.a = active ? 1 : 0;
            m_PanelImage.color = currentColor;
        }
    }
}
