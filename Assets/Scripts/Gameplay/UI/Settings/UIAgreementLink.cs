using Unity.BossRoom.Utils;
using UnityEngine;
using UnityEngine.EventSystems;

namespace Unity.BossRoom.Gameplay.UI
{
    public class UIAgreementLink : MonoBehaviour, IPointerClickHandler
    {
        [SerializeField] private string agreementKey;

        private string m_LinkUrl;

        void Start()
        {
            m_LinkUrl = ClientAgreement.GetAgreement(agreementKey).Url;
        }

        public void OnPointerClick(PointerEventData eventData)
        {
            if (!string.IsNullOrEmpty(m_LinkUrl) && eventData.button == PointerEventData.InputButton.Left)
            {
                Application.OpenURL(m_LinkUrl);
            }
        }
    }
}
