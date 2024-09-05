using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    public float speed = 1;
    public float speedUpMultiplier = 2.0f;
    public KeyCode speedUpKey = KeyCode.LeftShift;

    public float controllerDeadZone = 0.2f;

    public float rotationSmoothness = 1;

    public Camera currentCamera;

    public float gravity;
    public bool isApplyGravity;

    private CharacterController m_characterController;

    private Quaternion m_rotationTarget;

    private float _delta = 0.001f;



    

    // Start is called before the first frame update
    void Start()
    {
        m_characterController = GetComponent<CharacterController>();
        m_rotationTarget = transform.rotation;
    }

    // Update is called once per frame
    void Update()
    {
        Vector3 movementIntent = new Vector3(Input.GetAxis("Horizontal"), 0, Input.GetAxis("Vertical"));
        float speedMultiplier = Input.GetKey(speedUpKey) ? speedUpMultiplier : 1;
        if (movementIntent.magnitude > controllerDeadZone && currentCamera != null)
        {

            Vector3 lookDir = transform.position - currentCamera.transform.position;
            lookDir.y = 0;
            // player is underneath the camera
            if (lookDir.x == 0 && lookDir.z == 0)
            {
                lookDir = currentCamera.transform.forward;
                lookDir.y = 0;
            }

            movementIntent = Matrix4x4.Rotate(Quaternion.LookRotation(lookDir, Vector3.up)) * movementIntent;
            Vector3 moveDelta = movementIntent * Time.deltaTime * speed * speedMultiplier;
            m_characterController.Move(moveDelta);

            m_rotationTarget = Quaternion.LookRotation(moveDelta.normalized, Vector3.up);
        }
        
        // movement smoothness improvement
        if (Mathf.Abs(Quaternion.Dot(m_rotationTarget, transform.rotation)) < 1 - _delta)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, m_rotationTarget, Time.deltaTime * rotationSmoothness);
        }
        // transform.rotation = m_rotationTarget;

        // gravity
        
    }

    private void LateUpdate()
    {
        if (isApplyGravity)
        {
            m_characterController.Move(Vector3.down * Time.deltaTime * gravity);
        }
    }

}
