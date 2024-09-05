using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraFollow : MonoBehaviour
{
    public CameraTargetConstraint target;
    public float smoothness = 0.5f;
    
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
            m_targetRotation = Quaternion.LookRotation(target.GetTargetPosition() - transform.position);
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
}
