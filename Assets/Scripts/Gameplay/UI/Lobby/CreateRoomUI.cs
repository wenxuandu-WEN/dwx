using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using VContainer;

namespace Unity.BossRoom.Gameplay.UI
{
    public class CreateRoomUI : MonoBehaviour
    {
        [SerializeField] InputField m_RoomNameInputField;
        [SerializeField] GameObject m_LoadingIndicatorObject;
        [SerializeField] Toggle m_IsPrivate;
        [SerializeField] CanvasGroup m_CanvasGroup;
        [SerializeField] InputField m_JoinCodeInputField;
        [Inject] LobbyUIMediator m_LobbyUIMediator;

        void Awake()
        {
            EnableLobbyUI();
        }

        void EnableLobbyUI()
        {
            m_LoadingIndicatorObject.SetActive(false);
        }

        public void OnCreateClick()
        {
            m_LobbyUIMediator.CreateRoomRequest(m_RoomNameInputField.text, m_JoinCodeInputField.text);
        }

        public void Show()
        {
            m_CanvasGroup.alpha = 1f;
            m_CanvasGroup.blocksRaycasts = true;
            m_RoomNameInputField.text = GetRandomName();
        }

        public void Hide()
        {
            m_CanvasGroup.alpha = 0f;
            m_CanvasGroup.blocksRaycasts = false;
        }

        private string GetRandomName()
        {
            int index = Random.Range(0, _gameList.Count);
            int num = Random.Range(1000, 9999);
            return $"{_gameList[index]}-{num}";
        }

        // 房间名称
        private List<string> _gameList = new()
        {
            
            "逐风者",
            "星辰骑士",
            "烈焰先锋",
            "苍穹卫队",
            "碧海行者",
            "雷霆之翼",
            "影刃联盟",
            "荒野猎人",
            "暗夜精灵",
            "银月守护",
            "幻影旅团",
            "破晓战队",
            "霜狼战士",
            "狂风之怒",
            "赤焰军团",
            "青龙卫士",
            "玄武铁骑",
            "白虎之力",
            "朱雀之魂",
            "黑豹先锋",
            "烈日先锋",
            "冰霜之心",
            "雷鸣战队",
            "疾风行者",
            "光明使者",
            "暗影刺客",
            "狂沙战士",
            "碧空骑士",
            "神龙卫队",
            "玄影旅团",
            "火焰之刃",
            "寒冬战狼",
            "星光联盟",
            "无畏先锋",
            "银翼守护",
            "铁血军团",
            "风暴之眼",
            "苍龙之力",
            "赤焰战士",
            "黑夜行者"
        };
    }
}
