using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Unity.BossRoom.LocalRoomInfo;
using UnityEngine.Serialization;
using VContainer;

namespace Unity.BossRoom.Gameplay.UI
{
    public class UIGameInfo : MonoBehaviour
    {
        [SerializeField]
        private TextMeshProUGUI roomNameText;
        [SerializeField]
        private TextMeshProUGUI userNameText;

        private LocalRoom m_LocalRoom;
        private LocalRoomUser m_LocalRoomUser;

        [Inject]
        private void InjectDependencies(LocalRoom localRoom, LocalRoomUser localRoomUser)
        {
            m_LocalRoom = localRoom;
            m_LocalRoom.changed += UpdateRoom;
            m_LocalRoomUser = localRoomUser;
            m_LocalRoomUser.changed += UpdateLocalUser;
        }

        void Awake()
        {
            UpdateRoom(m_LocalRoom);
            UpdateLocalUser(m_LocalRoomUser);
        }

        private void OnDestroy()
        {
            m_LocalRoom.changed -= UpdateRoom;
            m_LocalRoomUser.changed -= UpdateLocalUser;
        }

        private void UpdateRoom(LocalRoom localRoom)
        {
            roomNameText.text = localRoom.RoomName;
        }
        
        private void UpdateLocalUser(LocalRoomUser localRoomUser)
        {
            userNameText.text = localRoomUser.DisplayName;
        }
    }
}
