using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PressureBoard : MonoBehaviour
{
    public GameObject door; 

    public FUNCTION func = FUNCTION.PRESSURE_BOARD;
    public float weight = 0.0f;
    

    private void OnTriggerEnter(Collider other)
    {

        if (other.CompareTag("Player") ||other.CompareTag("MoveableObject") || other.CompareTag("PlayerBodyPart"))
        {   if (func == FUNCTION.PRESSURE_BOARD) {
                door.SetActive(false);
            }
        }
        if (other.CompareTag("Player") ||other.CompareTag("MoveableObject") || other.CompareTag("PlayerBodyPart")) {
            if (func == FUNCTION.EQUAL_WEIGHT) {
                MoveableObject mo = other.gameObject.GetComponent<MoveableObject>();
                weight = mo.weight;
            }
        }
    }

    private void OnTriggerStay(Collider other)
    {

        if (other.CompareTag("Player") ||other.CompareTag("MoveableObject") || other.CompareTag("PlayerBodyPart"))
        {   if (func == FUNCTION.PRESSURE_BOARD) {
                door.SetActive(false);
            }
        }
        if (other.CompareTag("Player") ||other.CompareTag("MoveableObject") || other.CompareTag("PlayerBodyPart")) {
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
                door.SetActive(true);
            }
        }
        if (other.CompareTag("MoveableObject")) {
            if (func == FUNCTION.EQUAL_WEIGHT) {
                weight = 0.0f;
            }
        }
    }

    public enum FUNCTION {
        PRESSURE_BOARD,
        EQUAL_WEIGHT,
    }
}
