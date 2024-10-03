using System.Collections;
using System.Collections.Generic;
using System.Runtime.ConstrainedExecution;
using UnityEngine;

public class SettingsMenuBehaviour : CommandMenuBehaviour
{
    protected new void OnEnable()
    {
        base.OnEnable();
        SendMessageUpwards("openTab", "Camera");
    }
}
