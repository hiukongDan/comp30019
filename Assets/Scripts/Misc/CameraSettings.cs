using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="CameraSettings", menuName ="ConfigData/CameraSettings")]
public class CameraSettings : ScriptableObject
{
    public bool isInverseHorizontal = false;
    public bool isInverseVertical = false;
    public float cameraHorizontalSpeed = 20;
    public float cameraVerticalSpeed = 20;
    public Vector2 pitchLimits = new Vector2(-60, 60);
    public bool isAutoRotate = false;
}
