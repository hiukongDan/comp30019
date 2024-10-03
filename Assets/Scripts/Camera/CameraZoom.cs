using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class CameraZoom : MonoBehaviour
{
    public Camera currentCamera;

    public float smoothness;
    public float backSpeed;

    public float normalPoV;
    public float maxZoomPov;

    public float minStep;

    private float m_zoomPov;

    private InputController inputController;

    // Start is called before the first frame update
    void Start()
    {
        m_zoomPov = normalPoV;

        inputController = InputController.GetInstance();
    }

    // Update is called once per frame
    void Update()
    {
        if (inputController.GetKey(InputAction.ZOOM))
        {
            m_zoomPov = Mathf.Clamp(Mathf.Lerp(m_zoomPov, maxZoomPov, Time.deltaTime * smoothness) - minStep,
                maxZoomPov, normalPoV);
        } else
        {
            m_zoomPov = Mathf.Clamp(Mathf.Lerp(m_zoomPov, normalPoV, Time.deltaTime * backSpeed) + minStep,
                maxZoomPov, normalPoV);
        }
    }

    private void LateUpdate()
    {
        if (currentCamera != null)
        {
            currentCamera.fieldOfView = m_zoomPov;
        }
    }
}
