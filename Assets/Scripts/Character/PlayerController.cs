using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class PlayerController : MonoBehaviour
{
    //public float speed = 1;
    //public float speedUpMultiplier = 2.0f;
    public float controllerDeadZone = 0.2f;
    //public float rotationSmoothness = 1;
    public Camera currentCamera;
    public float gravity;
    public bool isApplyGravity;
    public float cameraTransitionGracePeriod = 1f;
    public float rotationDeadZone = 1f;

    public PlayerMovementData playerMovementData;

    private CharacterController m_characterController;
    private Quaternion m_rotationTarget;
    private readonly float _delta = 0.001f;
    private float cameraTransitionEventTimestamp = 0;
    private Vector3 prevMovementIntent;
    private Vector3 prevLookDir;
    private InputController inputController;

    

    // Start is called before the first frame update
    void Start()
    {
        m_characterController = GetComponent<CharacterController>();
        m_rotationTarget = transform.rotation;

        // Add listener to camera transition event
        Camera.main.GetComponent<CameraFollow>().cameraTransitionEvent.AddListener(OnCameraTransition);

        inputController = InputController.GetInstance();
    }

    // Update is called once per frame
    void Update()
    {
        if (inputController.currentInputLayer == InputController.InputLayerType.PLAY_LAYER)
        {
            if (cameraTransitionEventTimestamp + cameraTransitionGracePeriod > Time.time)
            {
                UpdateMovementOnCameraTransition();
            } else
            {
                UpdateMovement();
            }
        }
        
    }

    private void LateUpdate()
    {
        if (isApplyGravity)
        {
            m_characterController.Move(Vector3.down * Time.deltaTime * gravity);
        }
    }

    private void UpdateMovement()
    {
        Vector3 movementIntent = new Vector3(inputController.GetAxis(InputAxis.Horizontal), 0, inputController.GetAxis(InputAxis.Vertical));
        prevMovementIntent = movementIntent;
        float speedMultiplier = inputController.GetKey(InputAction.SPEED_UP) ? playerMovementData.speedUpMultiplier : 1;
        if (movementIntent.magnitude > controllerDeadZone && currentCamera != null)
        {

            // play walking sound
            //SoundManager.Instance.PlayWalkingSound();

            Vector3 lookDir = transform.position - currentCamera.transform.position;
            float angle = Vector3.Angle(lookDir, Vector3.up);
            // Debug.Log(angle);
            lookDir.y = 0;
            bool isUnderDeadZone = angle < rotationDeadZone || angle > 180 - rotationDeadZone;
            // player is underneath the camera
            if (isUnderDeadZone)
            {
                lookDir = currentCamera.transform.forward;
                lookDir.y = 0;
            }
            prevLookDir = lookDir;

            movementIntent = Matrix4x4.Rotate(Quaternion.LookRotation(lookDir, Vector3.up)) * movementIntent;
            Vector3 moveDelta = movementIntent * Time.deltaTime * playerMovementData.walkSpeed * speedMultiplier;
            m_characterController.Move(moveDelta);

            // rotate when player is out side of camera dead zone
            m_rotationTarget = Quaternion.LookRotation(moveDelta.normalized, Vector3.up);
        }
        else
        {
            // stop walking sound
            //SoundManager.Instance.StopWalkingSound();
        }

        // movement smoothness improvement
        if (Mathf.Abs(Quaternion.Dot(m_rotationTarget, transform.rotation)) < 1 - _delta)
        {
            transform.rotation = Quaternion.Slerp(transform.rotation, m_rotationTarget, Time.deltaTime * playerMovementData.rotateSpeed);
        }
        // transform.rotation = m_rotationTarget;

        // gravity
    }

    private void UpdateMovementOnCameraTransition()
    {
        // no rotation applied 
        Vector3 movementIntent = new Vector3(inputController.GetAxis(InputAxis.Horizontal), 0, inputController.GetAxis(InputAxis.Vertical));
        float speedMultiplier = inputController.GetKey(InputAction.SPEED_UP) ? playerMovementData.speedUpMultiplier : 1;
        if (movementIntent.magnitude > controllerDeadZone 
            && currentCamera != null 
            && Vector3.Distance(movementIntent, prevMovementIntent) < _delta)
        {
            movementIntent = Matrix4x4.Rotate(Quaternion.LookRotation(prevLookDir, Vector3.up)) * movementIntent;
            Vector3 moveDelta = movementIntent * Time.deltaTime * playerMovementData.walkSpeed * speedMultiplier;
            m_characterController.Move(moveDelta);

            // extending grace period
            cameraTransitionGracePeriod = Time.time;
        } else
        {
            cameraTransitionEventTimestamp -= cameraTransitionGracePeriod;  // end of grace period
        }
    }

    public void Teleport(Vector3 position)
    {
        transform.position = position;
    }

    private void OnCameraTransition()
    {
        cameraTransitionEventTimestamp = Time.time;
    }

}
