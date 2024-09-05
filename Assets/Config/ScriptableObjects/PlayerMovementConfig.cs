using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName="newPlayerMovementConfig", menuName="ConfigData/PlayerMovementConfig")]
public class PlayerMovementConfig : ScriptableObject
{
    // Movement
    public float speed = 1f;
    public float speedUpSpeed = 2f;


    public float controllerDeadZone = 0.2f;
    public float rotationSmoothness = 1;
    public float gravity = 1.0f;


    


    // Controller

}
