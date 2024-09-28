using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class CameraThirdPerson : MonoBehaviour
{
    public Vector3 followRotation = Vector3.zero;
    public Transform followingCenter;
    private InputController inputController;

    public bool PlayerMovementIntention { get; private set; }
    public float playerMovementIntentionThreshold = 0.1f;
    public float playerMovementCameraIntentionThreshold = 0.1f;

    private float playerLastInputTimestamp;
    [Tooltip("in Seconds")]
    public float cameraAutoAdjustmentDelay = 2.0f;

    public CameraSettings cameraSettings;

    private CharacterController m_characterController;

    private Vector2 _rotation;

    private Vector2 intendedMovementCamera;
    private Vector2 intendedMovement;

    //public float whiskerAngle = 90;
    //public int whiskerNumbers = 5;

    // Start is called before the first frame update
    void Start()
    {
        inputController = InputController.GetInstance();

        // initialize rotation
        transform.position = followingCenter.position;
        transform.rotation = Quaternion.Euler(followRotation);

        playerLastInputTimestamp = Time.time;

        m_characterController = GetComponent<CharacterController>();

        _rotation = followRotation;

        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    private void OnEnable()
    {
        Cursor.visible = false;
    }

    // Update is called once per frame
    void Update()
    {
        // player input
        intendedMovementCamera.x = inputController.GetAxis(InputAxis.R_Horizontal);
        intendedMovementCamera.y = inputController.GetAxis(InputAxis.R_Vertical);
        intendedMovement.x = inputController.GetAxis(InputAxis.Horizontal);
        intendedMovement.y = inputController.GetAxis(InputAxis.Vertical);

        // Debug.Log($"camera={intendedMovementCamera} movement={intendedMovement}");

        if (inputController.currentInputLayer == InputController.InputLayerType.PLAY_LAYER)
        {
            if (intendedMovementCamera.magnitude > playerMovementCameraIntentionThreshold)
            {
                // adjust camera according to player input
                CameraMovement(intendedMovementCamera);

                playerLastInputTimestamp = Time.time;
            } else
            {
                // auto adjust camera if no player input for a period of time
                if (playerLastInputTimestamp + cameraAutoAdjustmentDelay < Time.time 
                    && intendedMovement.magnitude > playerMovementIntentionThreshold)
                {
                    CameraAutoMovement(intendedMovement);
                }
            }

            transform.position = followingCenter.position;
        }
    }

    private void CameraAutoMovement(Vector2 playerMovement)
    {
        float rotY = (cameraSettings.isInverseHorizontal ? -1 : 1) * playerMovement.x * Time.deltaTime * cameraSettings.cameraHorizontalSpeed;
        _rotation.y += rotY;
        transform.localRotation = Quaternion.Euler(_rotation.x, _rotation.y, 0);
    }

    private void CameraMovement(Vector2 cameraMovement)
    {
        float rotY = (cameraSettings.isInverseHorizontal ? -1 : 1) * cameraMovement.x * Time.deltaTime * cameraSettings.cameraHorizontalSpeed;
        _rotation.y += rotY;
        _rotation.x += (cameraSettings.isInverseVertical ? 1 : -1) * cameraMovement.y * Time.deltaTime * cameraSettings.cameraVerticalSpeed;
        _rotation.x = Mathf.Clamp(_rotation.x, cameraSettings.pitchLimits.x, cameraSettings.pitchLimits.y);
        transform.localRotation = Quaternion.Euler(_rotation.x, _rotation.y, 0);
    }

    //private void WhiskerDitection()
    //{

    //}
}
