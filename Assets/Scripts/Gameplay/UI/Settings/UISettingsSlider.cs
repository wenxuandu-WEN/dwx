using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

namespace Unity.BossRoom.Gameplay.UI
{
    public class UISettingsSlider : MonoBehaviour
    {
        [SerializeField] private Slider m_Slider;

        [SerializeField] private Text m_SliderValue;

        // Start is called before the first frame update
        void Start()
        {
            UpdateValueText(m_Slider.value);

            m_Slider.onValueChanged.AddListener(OnSliderValueChanged);
        }

        void OnSliderValueChanged(float value)
        {
            UpdateValueText(value);
        }

        void UpdateValueText(float value)
        {
            m_SliderValue.text = value.ToString(m_Slider.wholeNumbers ? "0" : "0.0");
        }
        
        private void OnDestroy()
        {
            m_Slider.onValueChanged.RemoveListener(OnSliderValueChanged);
        }
    }
}
