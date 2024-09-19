using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControllerKeyTester : MonoBehaviour
{
    // public KeyCode[] keyCodes;
    public KeyCode startKey;
    public KeyCode endKey;
    public string[] axes;

    private float prev = 0;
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

        for (int i = 0; i < axes.Length; i++)
        {
            if (Mathf.Abs(Input.GetAxis(axes[i])) > 0.5)
            {
                Debug.Log($"Axis {axes[i]} detected with value={Input.GetAxis(axes[i])}");
            }
        }

    }
}
