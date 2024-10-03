using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraSettingsTab : MonoBehaviour
{
    public CameraSettings cameraSettings;

    public void OnToggleCameraInverseXAxis(bool inverse)
    {
        if (cameraSettings != null)
        {
            cameraSettings.isInverseHorizontal = inverse;
        }
    }

    public void OnToggleCameraInverseYAxis(bool inverse)
    {
        if (cameraSettings != null)
        {
            cameraSettings.isInverseVertical = inverse;
        }
    }

    
}
