using System;
using Unity.BossRoom.Gameplay.GameplayObjects.Character;
using Unity.Netcode;
using UnityEngine;

namespace Unity.BossRoom.Gameplay.Actions
{
    /// <summary>
    /// Action for dropping "Heavy" items.
    /// </summary>
    public partial class DropAction
    {

        public override bool OnStartClient(ClientCharacter clientCharacter)
        {
            base.OnStartClient(clientCharacter);

            m_ActionStartTime = Time.time;

            return true;
        }

        public override bool OnUpdateClient(ClientCharacter clientCharacter)
        {
            Debug.LogWarning("On DropAction UpdateClient");
            if (Time.time > m_ActionStartTime + Config.ExecTimeSeconds)
            {
                // drop the pot in space
                clientCharacter.serverCharacter.DropActionServerRpc();

                return ActionConclusion.Stop;
            }

            return ActionConclusion.Continue;
        }
    }
}
