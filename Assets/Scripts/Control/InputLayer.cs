using System.Collections;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

[CreateAssetMenu(fileName ="newInputLayerData", menuName ="ConfigData/InputLayer")]
public class InputLayer : ScriptableObject
{
    // Enabled keys and axes
    public InputAction[] inputMask;
    public InputAxis[] inputAxes;

    public bool isContainsAction(InputAction action)
    {
        return (inputMask.Length > 0 && inputMask.Contains<InputAction>(action));
    }

    public bool isContainsAxis(InputAxis axis)
    {
        return (inputAxes.Length > 0 && inputAxes.Contains<InputAxis>(axis));
    }
}
