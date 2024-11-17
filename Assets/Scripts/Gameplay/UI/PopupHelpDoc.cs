using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using Newtonsoft.Json;

namespace Unity.BossRoom.Gameplay.UI
{
    public class PopupHelpDoc : MonoBehaviour
    {
        [SerializeField] public Transform m_Parent;

        private GameObject m_popupItem;

        private const string PopupName = "PopupDocPanel";

        private Dictionary<string, DocItem> m_helpDocs;

        private Text m_Title;
        private Text m_SubTitle;
        private Text m_Content;

        [Serializable]
        private class DocItem
        {
            public string Title;
            public string SubTitle;
            public string Content;
        }

        [Serializable]
        private class HelpDocWrapper
        {
            public Dictionary<string, DocItem> SettingsDoc;
        }

        private void Start()
        {
            var jsonTextFile = Resources.Load<TextAsset>("HelpDoc");
            if (jsonTextFile != null)
            {
                var wrapper = JsonConvert.DeserializeObject<HelpDocWrapper>(jsonTextFile.text);
                m_helpDocs = wrapper.SettingsDoc;
            }
            else
            {
                Debug.LogError("Failed to load HelpDoc");
            }
        }

        public void LoadPopup(string key)
        {
            if (m_popupItem == null)
            {
                var popupItem = Resources.Load(PopupName) as GameObject;
                if (popupItem != null)
                {
                    m_popupItem = Instantiate(popupItem, m_Parent);
                    m_popupItem.name = PopupName;
                    var titleTransform = m_popupItem.transform.Find("PopupDocContent/Title");
                    var subtitleTransform = m_popupItem.transform.Find("PopupDocContent/SubTitle");
                    var contentTransform = m_popupItem.transform.Find("PopupDocContent/Content");

                    if (titleTransform == null || subtitleTransform == null || contentTransform == null)
                    {
                        Debug.LogError("Error transform of PopupDocContent");
                        return;
                    }

                    m_Title = titleTransform.GetComponent<Text>();
                    m_SubTitle = subtitleTransform.GetComponent<Text>();
                    m_Content = contentTransform.GetComponent<Text>();
                }
                else
                {
                    Debug.LogError("Failed to init PopupDocContent");
                    return;
                }
            }

            if (m_helpDocs != null && m_helpDocs.TryGetValue(key, out var doc))
            {
                m_Title.text = doc.Title;
                m_SubTitle.text = doc.SubTitle;
                m_Content.text = doc.Content;
                m_popupItem.SetActive(true);
            }
            else
            {
                Debug.LogError("Error key of HelpDoc: " + key);
            }
        }
    }
}
