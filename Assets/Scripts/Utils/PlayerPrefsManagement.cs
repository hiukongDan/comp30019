using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerPrefsManagement : MonoBehaviour
{
    public void OnGUI()
    {
        if (GUI.Button(new Rect(50, 50, 200, 100), "Delete All Prefs"))
        {
            PlayerPrefs.DeleteAll();
            Debug.Log("Delete all PlayerPrefs");
        }
    }
}
