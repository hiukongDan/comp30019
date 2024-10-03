using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "newControllerSettings", menuName = "ConfigData/ControllerSettings")]
public class ControllerSettings : ScriptableObject 
{
    public InputController.InputProfileType inputProfileType;
}
