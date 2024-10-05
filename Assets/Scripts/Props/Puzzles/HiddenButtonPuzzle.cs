using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HiddenButtonPuzzle : MonoBehaviour
{
    public GameObject hornshroom1;
    public GameObject hornshroom2;
    public GameObject button;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (hornshroom1.activeSelf && hornshroom2.activeSelf) {
            button.SetActive(true);
        }
    }
}
