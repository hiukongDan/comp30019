using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;
using UnityEngine.Events;

[RequireComponent(typeof(Camera))]
public class CameraFollow : MonoBehaviour, ICameraEventListener
{
    public CameraTargetConstraint target;
    public float smoothness = 0.5f;
    public float followDeadZone = 5f;   // prevent gimbol lock

    public UnityEvent cameraTransitionEvent;
    
    private Camera m_camera;

    private Quaternion m_targetRotation;





    // Start is called before the first frame update
    void Start()
    {
        m_camera = GetComponent<Camera>();
    }

    private void Update()
    {
        if (target != null)
        {
            Vector3 dir = target.GetTargetPosition() - transform.position;
            float angle = Vector3.Angle(dir, Vector3.up);
            if (angle > followDeadZone && angle < 180 - followDeadZone)
            {
                m_targetRotation = Quaternion.LookRotation(dir, Vector3.up);
            }
        }
    }

    // Update is called once per frame
    void LateUpdate()
    {
        if (target != null)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, m_targetRotation, Time.deltaTime * smoothness);
        }
    }

    public void OnCameraTransition(ICameraEventListener.CameraTransitionEvent e)
    {
        // hard setting
        transform.position = e.position;
        transform.rotation = e.rotation;

        // inform others
        cameraTransitionEvent.Invoke();
    }
}
