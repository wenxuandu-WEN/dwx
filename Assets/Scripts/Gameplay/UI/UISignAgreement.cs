using System.Collections;
using TMPro;
using Unity.BossRoom.Utils;
using UnityEngine;
using UnityEngine.UI;

namespace Unity.BossRoom.Gameplay.UI
{
    [RequireComponent(typeof(Toggle), typeof(TextMeshProUGUI), typeof(CanvasGroup))]
    public class UISignAgreement : MonoBehaviour
    {
        [SerializeField] private Toggle agreeToggle;
        [SerializeField] private TextMeshProUGUI agreementText;
        [SerializeField] private CanvasGroup hintCanvasGroup;

        private bool m_HintShowing = false;

        private static bool s_AgreeToggleStatus = false;

        void Start()
        {
            hintCanvasGroup.alpha = 0;
            InitAgreementText();
            agreeToggle.isOn = s_AgreeToggleStatus;
        }

        private void InitAgreementText()
        {
            const string template = "<link=\"{0}\"><color=#2196F3>《{1}》</color></link>";
            var tos = ClientAgreement.GetAgreement("Tos");
            var privacy = ClientAgreement.GetAgreement("Privacy");
            var thirdParty = ClientAgreement.GetAgreement("ThirdParty");
            var tosStr = string.Format(template, tos.Url, tos.Name);
            var privacyStr = string.Format(template, privacy.Url, privacy.Name);
            var thirdPartyStr = string.Format(template, thirdParty.Url, thirdParty.Name);
            agreementText.text = $"我已阅读并同意{tosStr}、{privacyStr}和{thirdPartyStr}";;
        }
        
        void Update()
        {
            if (Input.GetMouseButtonDown(0))
            {
                int linkIndex = TMP_TextUtilities.FindIntersectingLink(agreementText, Input.mousePosition, null);
                if (linkIndex != -1)
                {
                    var linkInfo = agreementText.textInfo.linkInfo[linkIndex];
                    OpenUrl(linkInfo.GetLinkID());
                }
            }
        }

        public bool Agreed()
        {
            s_AgreeToggleStatus = agreeToggle.isOn;
            return s_AgreeToggleStatus;
        }

        public void ShowHint()
        {
            if (!agreeToggle.isOn && !m_HintShowing)
            {
                StartCoroutine(HandleShowHint());
            }
            
        }

        IEnumerator HandleShowHint()
        {
            m_HintShowing = true;
            const float fadeDuration = 1f;
            const float displayDuration = 0.5f;
            
            const float fadeSpeed = 1f / fadeDuration;
            hintCanvasGroup.alpha = 1;
            yield return new WaitForSeconds(displayDuration);

            for (float t = 0; t < fadeDuration; t += Time.deltaTime)
            {
                hintCanvasGroup.alpha = 1 - t * fadeSpeed;
                yield return null;
            }
            hintCanvasGroup.alpha = 0;
            m_HintShowing = false;
        }
        
        private void OpenUrl(string url)
        {
            if (!string.IsNullOrEmpty(url))
            {
                Application.OpenURL(url);
            }
        }
    }
}
