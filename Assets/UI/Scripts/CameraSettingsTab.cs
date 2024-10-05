using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CameraSettingsTab : MonoBehaviour
{
    public CameraSettings cameraSettings;

    private void OnEnable()
    {
        Toggle xToggle = transform.Find("InverseX/Toggle").GetComponent<Toggle>();
        Toggle yToggle = transform.Find("InverseY/Toggle").GetComponent <Toggle>();
        Toggle arToggle = transform.Find("AutoRotate/Toggle").GetComponent<Toggle>();
        Slider xSlider = transform.Find("HorizontalSpeed/Slider").GetComponent<Slider>();
        Slider ySlider = transform.Find("VerticalSpeed/Slider").GetComponent<Slider>();

        if (cameraSettings != null)
        {
            xToggle.isOn = cameraSettings.isInverseHorizontal;
            yToggle.isOn = cameraSettings.isInverseVertical;
            arToggle.isOn = cameraSettings.isAutoRotate;
            xSlider.value = cameraSettings.cameraHorizontalSpeed;
            ySlider.value = cameraSettings.cameraVerticalSpeed;
        }
    }

    public void OnToggleCameraInverseXAxis(Toggle toggle)
    {
        if (cameraSettings != null)
        {
            cameraSettings.isInverseHorizontal = toggle.isOn;
        }
    }

    public void OnToggleCameraInverseYAxis(Toggle toggle)
    {
        Debug.Log(toggle.isOn);
        if (cameraSettings != null)
        {
            cameraSettings.isInverseVertical = toggle.isOn;
        }
    }

    public void OnChangeHorizontalSpeed(Slider slider)
    {
        Debug.Log(slider.value);
        if (cameraSettings != null)
        {
            cameraSettings.cameraHorizontalSpeed = slider.value;
        }
    }

    public void OnChangeVerticalSpeed(Slider slider)
    {
        if (cameraSettings != null)
        {
            cameraSettings.cameraVerticalSpeed = slider.value;
        }
    }

    public void OnChangeAutoRotate(Toggle toggle)
    {
        if (cameraSettings != null)
        {
            cameraSettings.isAutoRotate = toggle.isOn;
        }
    }
}
