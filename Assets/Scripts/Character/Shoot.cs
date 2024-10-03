using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Shoot : MonoBehaviour
{
    private int flag = 0;
    private int time = 0;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            // mouse left clicked
            if (flag == 0){
                transform.Rotate(0, 55, 0);
                flag = 1;
            }
        }
        if (flag == 1){
                time ++;
                if (time == 30){
                    transform.Rotate(0,-55,0);
                    flag = 0;
                    time = 0;
                }
            }
    }
}
