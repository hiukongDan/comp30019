using System.Collections;
using System.Collections.Generic;
using System.Data;
using UnityEngine;
using UnityEngine.UIElements;

[RequireComponent(typeof(Collider))]
public class CameraVolumn : MonoBehaviour
{
    [Tooltip("Move camera to position")]
    public bool isTransitOnEnter = false;
    [Tooltip("Return camera to previous position")]
    public bool isTransitOnExit = false;

    public Transform targetPosition;
    private Vector3 previousPosition;

    private ICameraEventListener.CameraTransitionEvent cameraTransitionEvent;

    public void Start()
    {
        previousPosition = targetPosition.position;
    }

    private void OnTriggerEnter(Collider other)
    {
        // Debug.Log("Enter trigger camera");
        if (isTransitOnEnter && other.tag == "Player" && Camera.main.transform.position != targetPosition.position)
        {
            TransformCameraPosition(targetPosition.position, other.transform.position);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (isTransitOnExit && other.tag == "Player" && Camera.main.transform.position != previousPosition)
        {
            TransformCameraPosition(previousPosition, other.transform.position);
        }
    }


    // transform camera position
    void TransformCameraPosition(Vector3 cameraPosition, Vector3 playerPosition)
    {
        cameraTransitionEvent.position = cameraPosition;
        cameraTransitionEvent.rotation = Quaternion.LookRotation(playerPosition-cameraPosition, Vector3.up);
        if (Camera.main.GetComponent<CameraFollow>() != null)
        {
            previousPosition = Camera.main.transform.position;
            Camera.main.SendMessage("OnCameraTransition" +
            "", cameraTransitionEvent);
        }
    }

    
}
