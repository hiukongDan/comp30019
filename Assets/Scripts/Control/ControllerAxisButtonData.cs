using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ControllerAxisButtonData
{
    private readonly static Dictionary<KeyCode, string> _xboxButtonName = new Dictionary<KeyCode, string>
    {
        {KeyCode.JoystickButton0, "A" },
        {KeyCode.JoystickButton1, "B" },
        {KeyCode.JoystickButton2, "X" },
        {KeyCode.JoystickButton3, "Y" },
        {KeyCode.JoystickButton4, "LB" },
        {KeyCode.JoystickButton5, "RB" },
        {KeyCode.JoystickButton6, "View" },
        {KeyCode.JoystickButton7, "Menu" },
        {KeyCode.JoystickButton8, "LS" },
        {KeyCode.JoystickButton9, "RS" }
    };

    private readonly static Dictionary<KeyCode, string> _psButtonName = new Dictionary<KeyCode, string>
    {
        {KeyCode.JoystickButton0, "Square" },
        {KeyCode.JoystickButton1, "Cross" },
        {KeyCode.JoystickButton2, "Circle" },
        {KeyCode.JoystickButton3, "Triangle" },
        {KeyCode.JoystickButton4, "L1" },
        {KeyCode.JoystickButton5, "R1" },
        {KeyCode.JoystickButton6, "L2" },
        {KeyCode.JoystickButton7, "R2" },
        {KeyCode.JoystickButton8, "Share" },
        {KeyCode.JoystickButton9, "Options" },
        {KeyCode.JoystickButton10, "L3" },
        {KeyCode.JoystickButton11, "R3" },
        {KeyCode.JoystickButton12, "PS Button" },
        {KeyCode.JoystickButton13, "Touchpad" }
    };

    private readonly static Dictionary<string, string> _xboxAxisName = new Dictionary<string, string>
    {
        {"X axis", "Left Stick" },
        {"Y axis", "Left Stick" },
        {"3rd axis", "Tiggers" },
        {"4th axis", "Right Stick" },
        {"5th axis", "Right Stick" },
        {"6th axis", "DPAD" },
        {"7th axis", "DPAD" },
        {"9th axis", "Left Trigger" },
        {"10th axis", "Right Trigger" }
    };

    private readonly static Dictionary<string, string> _psAxisName = new Dictionary<string, string>
    {
        {"X axis", "Left Stick" },
        {"Y axis", "Left Stick" },
        {"3rd axis", "Right Stick" },
        {"6th axis", "Right Stick" },
        {"7th axis", "DPAD" },
        {"8th axis", "DPAD" },
    };

    public static string GetXBoxButtonName(KeyCode keyCode)
    {
        if (_xboxButtonName.ContainsKey(keyCode))
        {
            return _xboxButtonName[keyCode];
        }
        return $"Unknown Button {keyCode}";
    }

    public static string GetPSButtonName(KeyCode keyCode)
    {
        if (_psButtonName.ContainsKey(keyCode))
        {
            return _psButtonName[keyCode];
        }
        return $"Unknown Button {keyCode}";
    }

    public static string GetXBoxAxisName(string axis)
    {
        if (_xboxAxisName.ContainsKey(axis)) 
        {
            return _xboxAxisName[axis];
        }
        return $"Unknown Axis {axis}";
    }

    public static string GetPSAxisName(string axis)
    {
        if (_psAxisName.ContainsKey(axis))
        {
            return _psAxisName[axis];
        }
        return $"Unknown Axis {axis}";
    }




}
