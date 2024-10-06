using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ListenAndPress : MonoBehaviour
{   
    private string[] oders = {"3", "2", "5", "4", "1"};
    private ButtonController[] buttons = new ButtonController[5];
    private int count = 0;
    public GameObject door;

    void Start()
    {   int i = 0;
        foreach (Transform child in gameObject.transform)
        {
            ButtonController bc = child.gameObject.GetComponent<ButtonController>();
            buttons[i] = bc;
            i += 1;
        }
    }

    // Update is called once per frame
    void Update()
    {   
        if (count == 5) {
            door.SetActive(false);
        }
        
    }

    public void AfterPressing(string name) {
        Debug.Log(count);
        if (name == oders[count]) {
            count += 1;
        }else {
            count = 0;
        }
    }
}
