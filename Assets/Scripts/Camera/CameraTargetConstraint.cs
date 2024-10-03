using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraTargetConstraint : MonoBehaviour
{
    public Camera currentCamera;

    public float radius;
    public Vector3 offset;
    public float controllerDeadZone;

    public float speed;

    public float fallbackSmoothness;

    [Range(0f, 1f)]
    public float angleDeadZone;

    public CameraSettings cameraSettings;

    private Vector3 m_targetPos;

    private float radius2;

    private InputController inputController;

    // private float _delta = 0.01f;

    void Start()
    {
        m_targetPos = transform.position + offset;
        radius2 = radius * radius;

        inputController = InputController.GetInstance();
    }

    void Update()
    {
        if (inputController.currentInputLayer == InputController.InputLayerType.PLAY_LAYER)
        {
            Vector3 playerInputRaw = new Vector3(inputController.GetAxis(InputAxis.R_Horizontal), 0, inputController.GetAxis(InputAxis.R_Vertical));
            Vector3 playerMovementIntent = new Vector3(inputController.GetAxis(InputAxis.Horizontal), 0, inputController.GetAxis(InputAxis.Vertical));
            Vector3 camDir = currentCamera.transform.forward;
            Vector3 transformCenter = transform.position + offset;

            Vector3 newPlaneForward = currentCamera.transform.up;
            Vector3 newPlaneUp = -camDir;

            // if player not moving and start looking around
            if (playerMovementIntent.magnitude < controllerDeadZone && playerInputRaw.magnitude > controllerDeadZone
                && currentCamera != null && camDir.magnitude > 0)
            {
                Vector3 playerInput = playerInputRaw;
                playerInput.x *= (cameraSettings.isInverseHorizontal ? -1 : 1) * cameraSettings.cameraHorizontalSpeed;
                playerInput.z *= (cameraSettings.isInverseVertical ? -1 : 1) * cameraSettings.cameraVerticalSpeed;
                Vector3 moveDelta = (Vector3)(Matrix4x4.Rotate(Quaternion.LookRotation(newPlaneForward, newPlaneUp)) * playerInput)
                    * Time.deltaTime * speed;

                Vector3 newTargetPos = transformCenter + Vector3.ClampMagnitude(m_targetPos + moveDelta - transformCenter, radius2);
                Vector3 newTargetDir = (newTargetPos - currentCamera.transform.position).normalized;
                // Debug.Log(Vector3.Dot(newTargetDir, Vector3.down));
                if (Vector3.Dot(newTargetDir, Vector3.down) < 1 - angleDeadZone)
                {
                    m_targetPos = newTargetPos;
                }
            }
            // if player not looking around then set target to origin and the input profile is not keyboard mouse
            else if (
                (inputController.currentProfile == InputController.InputProfileType.KEYBOARD_MOUSE && playerMovementIntent.magnitude >= controllerDeadZone) ||
                inputController.currentProfile != InputController.InputProfileType.KEYBOARD_MOUSE)
            {
                // m_targetPos = Vector3.Lerp(m_targetPos, transform.position + offset, fallbackSmoothness);
                m_targetPos = transformCenter;
            }
        }
    }


    private void OnDrawGizmos()
    {
        Gizmos.color = Color.white;
        Gizmos.DrawWireSphere(transform.position + offset, radius);
    }

    public Vector3 GetTargetPosition()
    {
        return m_targetPos;
    }
}
