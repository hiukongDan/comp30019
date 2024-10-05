using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class EqualWeights : MonoBehaviour
{
    public GameObject board1;
    public GameObject board2;
    public GameObject door;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        PressureBoard p1 = board1.GetComponent<PressureBoard>();
        PressureBoard p2 = board2.GetComponent<PressureBoard>();
        if (p1.weight == p2.weight) {
            door.SetActive(true);
        }
    }
}
