using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="newInputMapping", menuName ="ConfigData/InputMapping")]
public class InputMapping : ScriptableObject
{
    public InputElement[] inputs;
    public AxisElement[] axes;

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
