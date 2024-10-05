using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.Events;

public class ToggleGroupController : MonoBehaviour
{
    private ToggleGroup toggleGroup;

    public UnityEvent toggleChangeEvent;

    public void Start()
    {
        toggleGroup = GetComponent<ToggleGroup>();
        for (int i = 0; i < transform.childCount; i++)
        {
            toggleGroup.RegisterToggle(transform.GetChild(i).GetComponent<Toggle>());
        }
    }

    public void OnToggleSelected(Toggle toggle)
    {
        foreach (Toggle t in toggleGroup.ActiveToggles())
        {
            if (t != toggle)
            {
                t.isOn = false;
            }
        }
        toggleChangeEvent.Invoke();
    }

}
