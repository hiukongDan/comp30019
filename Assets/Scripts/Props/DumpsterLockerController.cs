using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DumpsterLockerController : MonoBehaviour
{
    // Start is called before the first frame update
    private Animator animator;

    private InputController inputController;

    private float waitTime = 5.0f;

    void Start()
    {
        animator = gameObject.GetComponent<Animator>();
    

        inputController = InputController.GetInstance();

    }

    // Update is called once per frame
    void Update()
    {
  
    }


    void OnTriggerStay(Collider other) {
        if(other.tag == "Player" || other.tag == "PlayerBodyPart") {
            if (inputController.currentInputLayer==InputController.InputLayerType.PLAY_LAYER
                && inputController.GetKey(InputAction.INTERACTION)) 
            {
                animator.SetBool("open", true);
                StartCoroutine(Close());
            }
        }
    }

    IEnumerator Close()
    {
 
        yield return new WaitForSeconds(waitTime);
        animator.SetBool("open", false);
    }
}
