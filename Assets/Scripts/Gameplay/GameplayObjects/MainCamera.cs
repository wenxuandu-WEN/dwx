using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

namespace Unity.Multiplayer.Samples.BossRoom
{
    public class MainCamera : MonoBehaviour
    {
        public static Transform CameraTransform;
        private void Awake()
        {
            CameraTransform = this.transform;
        }
    }
}
