using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public interface ICameraEventListener
{
    public struct CameraTransitionEvent
    {
        public Vector3 position;
        public Quaternion rotation;
    }

    public void OnCameraTransition(CameraTransitionEvent e);
}
