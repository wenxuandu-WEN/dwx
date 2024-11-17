using System;
using Unity.BossRoom.Gameplay.UI;
using Unity.BossRoom.Utils;
using Unity.Netcode;
using UnityEngine;

namespace Unity.BossRoom.Gameplay.GameplayObjects.Character
{
    [RequireComponent(typeof(LineRenderer))]
    public class PlayerVoiceRange : MonoBehaviour
    {
        [SerializeField]
        private LineRenderer lineRenderer;
        
        private const int k_Segments = 180;
        private const float k_LineWidth = 0.2f;

        private void Start()
        {
            lineRenderer.startWidth = k_LineWidth;
            lineRenderer.endWidth = k_LineWidth;
            if (ClientPrefs.GetSpaceAudio() > 0)
            {
                CreateCircle(ClientPrefs.GetRangeAudioDistance());
            }
            UISettingsPanel.rangeAudioUpdated += CreateCircle;
        }

        private void OnDestroy()
        {
            UISettingsPanel.rangeAudioUpdated -= CreateCircle;
        }

        private void CreateCircle(float radius)
        {
            if (radius == 0)
            {
                lineRenderer.positionCount = 0;
                return;
            }
            lineRenderer.positionCount = k_Segments + 1;
            var angleStep = 360f/k_Segments;
            for (int i = 0; i <= k_Segments; i++)
            {
                var angle = i * angleStep * Mathf.Deg2Rad;
                var x = Mathf.Sin(angle) * radius;
                var z = Mathf.Cos(angle) * radius;

                lineRenderer.SetPosition(i, new Vector3(x, 0.1f, z));
            }
            lineRenderer.loop = true;
        }
    }
}
