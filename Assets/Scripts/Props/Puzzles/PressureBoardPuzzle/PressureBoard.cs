using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PressureBoard : MonoBehaviour
{
    public GameObject door; 
    private bool isActivated = false;
    public FUNCTION func = FUNCTION.PRESSURE_BOARD;
    public float weight = 0.0f;
    

    private void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("Player") || other.CompareTag("MoveableObject") || other.CompareTag("PlayerBodyPart"))
        {   if (func == FUNCTION.PRESSURE_BOARD) {
                if (!isActivated)
                {
                    isActivated = true;
                    ActivatePlate();
                }
            }
        }
        if (other.CompareTag("MoveableObject")) {
            if (func == FUNCTION.EQUAL_WEIGHT) {
                MoveableObject mo = other.gameObject.GetComponent<MoveableObject>();
                weight = mo.weight;
            }
        }
    }


    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player") || other.CompareTag("MoveableObject") || other.CompareTag("PlayerBodyPart"))
        {   
            if (func == FUNCTION.PRESSURE_BOARD) {
                if (isActivated)
                {
                    isActivated = false;
                    DeactivatePlate();
                }
            }
        }
        if (other.CompareTag("MoveableObject")) {
            if (func == FUNCTION.EQUAL_WEIGHT) {
                weight = 0.0f;
            }
        }
    }

    void ActivatePlate()
    {
      
        if (door != null)
        {
            door.SetActive(false); 
        }
    }

    void DeactivatePlate()
    {

        if (door != null)
        {
            door.SetActive(true);
        }
    }
    public enum FUNCTION {
        PRESSURE_BOARD,
        EQUAL_WEIGHT,
    }
}
