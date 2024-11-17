using TMPro;
using UnityEngine;

namespace Unity.BossRoom.Gameplay.UI
{
    public class UISubSettingsCanvas : MonoBehaviour
    {
        [SerializeField] private CanvasGroup canvasGroup;

        [SerializeField] private TMP_Dropdown dropdown;

        void Start()
        {
            UpdateCanvasGroup(dropdown.value);
            dropdown.onValueChanged.AddListener(UpdateCanvasGroup);
        }

        private void UpdateCanvasGroup(int dropdownIndex)
        {
            var open = dropdown && dropdownIndex > 0;
            canvasGroup.interactable = open;
            canvasGroup.alpha = open ? 1f : 0.12f;
        }
    }
}
