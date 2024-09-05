using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName="newKeyBindingConfig", menuName="ConfigData/KeyBindingConfig")]
public class KeyBindingConfig : ScriptableObject
{
    // Key Binding for keyboard and mouse
    public KeyCode Key_Movement_Up = KeyCode.W;
    public KeyCode Key_Movement_Down = KeyCode.S;
    public KeyCode Key_Movement_Left = KeyCode.A;
    public KeyCode Key_Movement_Right = KeyCode.D;

    // Key Binding for controller

}
