using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LogicRiddle : MonoBehaviour
{   
    public GameObject cerebral;
    public GameObject illusion1;
    public GameObject illusion2;
    public GameObject truth;
    private bool triggered;
    private Illusion i;
    // Start is called before the first frame update
    void Start()
    {   
        i = truth.GetComponent<Illusion>();
    }

    // Update is called once per frame
    void Update()
    {
        triggered = i.triggered;
        if (triggered) {
            cerebral.SetActive(true);
            illusion1.SetActive(false);
            illusion2.SetActive(false);
            truth.SetActive(false);
        }
    }
}
