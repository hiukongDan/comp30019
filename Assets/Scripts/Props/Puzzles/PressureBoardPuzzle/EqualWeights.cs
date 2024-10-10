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
        if (p1.weight == p2.weight && p1.weight != 0.0f && p2.weight != 0.0f) {
            if (door.name == "Elevator") {
                Vector3 targetPosition = new Vector3(-2.57f, -13.0f, -0.7800007f);
                StartCoroutine(MoveDown(targetPosition, 1.0f));
            } else {
                door.SetActive(false);
            }        
        }
    }

    IEnumerator MoveDown(Vector3 targetPosition, float MovingSpeed) {
        while (Mathf.Abs(door.transform.position.y - targetPosition.y) > 0.01f)
        {
            
            door.transform.position = Vector3.MoveTowards(transform.position, targetPosition, MovingSpeed * Time.deltaTime);
            
            yield return null; 
        }
    }
}
