using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ElevatorController : MonoBehaviour
{   
    private float FirstStop = -2.87f;
    private float FinalStop = -7.75f;
    private float MovingSpeed = 0.4f;
    private Vector3 startPosition;
    private Vector3 targetPosition;

    private bool OnTop = true;
    
    private bool OnStop1 = false;


    private float waitTime = 2.0f;
    public bool autoMove = true;



    private InputController inputController;


    // Start is called before the first frame update
    void Start()
    {
        startPosition = transform.position;
        targetPosition = new Vector3(startPosition.x, FirstStop, startPosition.z);
        inputController = InputController.GetInstance();
    }

    // Update is called once per frame
    void Update()
    {
        
    }


    public void move(float target) {
        targetPosition = new Vector3(startPosition.x, target, startPosition.z);
        StartCoroutine(StartMovingAfterDelay());
    }


    IEnumerator StartMovingAfterDelay()
    {
 
        yield return new WaitForSeconds(waitTime);
        StartCoroutine(MoveToDest());
    }

    IEnumerator MoveToDest()
    {

        while (Mathf.Abs(transform.position.y - targetPosition.y) > 0.01f)
        {
            
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, MovingSpeed * Time.deltaTime);
            
            yield return null; 
        }
        transform.position = targetPosition;
        yield return new WaitForSeconds(waitTime);

        if (autoMove) {
            if (OnTop) {
                targetPosition = new Vector3(startPosition.x, FirstStop, startPosition.z);
            } else if (OnStop1) {
                targetPosition = new Vector3(startPosition.x, startPosition.y, startPosition.z);
            }
            
            StartCoroutine(AutoMove());
        }
        
    }

    IEnumerator AutoMove() {

        while (Mathf.Abs(transform.position.y - targetPosition.y) > 0.01f)
        {
            
            transform.position = Vector3.MoveTowards(transform.position, targetPosition, MovingSpeed * Time.deltaTime);
            
            yield return null; 
        }
    }

    public float GetFirstStop() {
        OnTop = false;
        OnStop1 = true;
        return FirstStop;
    }

    public float GetInitialStop() {
        OnTop = true;
        OnStop1 = false;
        return startPosition.y;
    }

    public float GetFinalStop() {
        OnTop = false;
        OnStop1 = false;
        return FinalStop;
    }
}
