using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraThirdPerson : MonoBehaviour
{
    public float cameraSpeed = 1.0f;
    public float damping = 1.0f;
    public Vector3 followOffset = new Vector3(1,0,0);
    public Vector3 followRotation = Vector3.zero;
    private Transform player;
    private InputController inputController;

    // Start is called before the first frame update
    void Start()
    {
        player = GameObject.Find("/Player/Active/Player").transform;
        inputController = InputController.GetInstance();
        
        // initialize posiiton
        
    }

    // Update is called once per frame
    void Update()
    {
        transform.position = player.position + followOffset;
        transform.rotation = Quaternion.Euler(followRotation);

        // player input
        Vector2 intendedMovement = new Vector2(inputController.GetAxis(InputAxis.R_Horizontal), inputController.GetAxis(InputAxis.R_Vertical));
        if (intendedMovement.magnitude > 0)
        {

        }
    }
}
