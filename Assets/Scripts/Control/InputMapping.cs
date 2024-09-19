using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName ="newInputMapping", menuName ="ConfigData/InputMapping")]
public class InputMapping : ScriptableObject
{
    public InputElement[] inputs;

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

    [Serializable]
    public struct InputElement
    {
        public InputAction action;
        public KeyCode key;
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
        return Input.GetAxis(axis.ToString());
    }

}
