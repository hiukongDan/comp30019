using System;
using System.Collections;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class CameraZoom : MonoBehaviour
{
    public Camera currentCamera;

    public float deadZone = 0.1f;

    public float smoothness;
    public float backSpeed;

    public float normalPoV;
    public float maxZoomPov;

    public float minStep;

    private float m_zoomPov;

    // Start is called before the first frame update
    void Start()
    {
        m_zoomPov = normalPoV;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetAxis("Zoom") > deadZone)
        {
            m_zoomPov = Mathf.Clamp(Mathf.Lerp(m_zoomPov, maxZoomPov, Input.GetAxis("Zoom") * Time.deltaTime * smoothness) - minStep,
                maxZoomPov, normalPoV);
        } else
        {
            m_zoomPov = Mathf.Clamp(Mathf.Lerp(m_zoomPov, normalPoV, Input.GetAxis("Zoom") * Time.deltaTime * backSpeed) + minStep,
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
