using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="newInputMapping", menuName ="ConfigData/InputMapping")]
public class InputMapping : ScriptableObject
{
    public InputElement[] inputs;
    public AxisElement[] axes;
    public ActionAxisMappingElement[] actionAxes; // map InputAction to Axis

    private Dictionary<InputAction, KeyCode> _inputDict;
    private Dictionary<InputAction, KeyCode> InputDict
    {
        get
        {
            if (_inputDict == null)
            {
                _inputDict = new Dictionary<InputAction, KeyCode>();
                for (int i = 0; i < inputs.Length; i++)
                {
                    _inputDict.Add(inputs[i].action, inputs[i].key);
                }
            }
            return _inputDict;
        }
    }

    private Dictionary<InputAxis, string> _inputAxisDict;
    private Dictionary<InputAxis, string> InputAxisDict
    {
        get
        {
            if (_inputAxisDict == null)
            {
                _inputAxisDict = new Dictionary<InputAxis, string>();
                for (int i = 0; i < axes.Length; i++)
                {
                    _inputAxisDict.Add(axes[i].axis, axes[i].axisName);
                }
            }
            return _inputAxisDict;
        }
    }

    private Dictionary<InputAction, InputAxis> _inputAxisMappingDict;
    private Dictionary<InputAction, InputAxis> InputAxisMappingDict
    {
        get
        {
            if (_inputAxisMappingDict == null)
            {
                _inputAxisMappingDict = new Dictionary<InputAction, InputAxis>();
                for (int i = 0; i < actionAxes.Length; i++)
                {
                    _inputAxisMappingDict.Add(actionAxes[i].action, actionAxes[i].axis);
                }
            }
            return _inputAxisMappingDict;
        }
    }

    [Serializable]
    public struct InputElement
    {
        public InputAction action;
        public KeyCode key;
    }

    [Serializable]
    public struct AxisElement
    {
        public InputAxis axis;
        public string axisName;
    }

    [Serializable]
    public struct ActionAxisMappingElement
    {
        public InputAction action;
        public InputAxis axis;
        public float threshold; // the value of the axis representing a pressed action
        public bool isGreater; // is greater than the threshold for pressed action?
    }


    public bool GetKey(InputAction action)
    {
        return Input.GetKey(InputDict[action]);
    }

    public bool GetKeyUp(InputAction action)
    {
        return Input.GetKeyUp(InputDict[action]);
    }

    public bool GetKeyDown(InputAction action)
    {
        return Input.GetKeyDown(InputDict[action]);
    }

    public float GetAxis(InputAxis axis)
    {
        return Input.GetAxis(InputAxisDict[axis]);
    }

    public KeyCode GetKeyCode(InputAction action)
    {
        if (InputDict.ContainsKey(action))
        {
            return InputDict[action];
        }
        return KeyCode.None;
    }

    public string GetAxisName(InputAxis axis)
    {
        if (InputAxisDict.ContainsKey(axis))
        {
            return InputAxisDict[axis];
        }
        return "N/A";
    }

}
