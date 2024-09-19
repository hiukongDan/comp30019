using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControllerKeyTester : MonoBehaviour
{
    // public KeyCode[] keyCodes;
    public KeyCode startKey;
    public KeyCode endKey;
    // Start is called before the first frame update
    public void Update()
    {
        for (int i = (int)startKey; i < (int)endKey; i++)
        {
            if (Input.GetKeyDown((KeyCode)i))
            {
                Debug.Log($"KeyCode={(KeyCode)i}");
            }
        }
    }
}
