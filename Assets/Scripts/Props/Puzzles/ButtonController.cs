using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ButtonController : MonoBehaviour
{
    private Animator animator;
    public ButtonFunctions func = ButtonFunctions.NONE; 
    private GameObject player;

    public Vector3 TeleportTargetPosition;
    public GameObject HiddenEnemy;
    private Vector3 PlayerInitialPosition;

    private InputController inputController;
    public GameObject elevator;


    public float loseHpAmount = 0.5f;

    void Start()
    {
        animator = gameObject.GetComponent<Animator>();
        player = GameObject.FindWithTag("Player");
        PlayerInitialPosition = player.transform.localPosition;

        inputController = InputController.GetInstance();
 

    }

    // Update is called once per frame
    void Update()
    {
  
    }

    void OnTriggerEnter(Collider other) {
        if(other.tag == "Player") {
            if (inputController.currentInputLayer==InputController.InputLayerType.PLAY_LAYER
                && inputController.GetKeyUp(InputAction.INTERACTION)) 
            {
                animator.SetBool("pressed", true);
                PerformAction(func);
            }else {
                animator.SetBool("pressed", true);
            }
        }
    }


    void OnTriggerStay(Collider other) {
        if(other.tag == "Player") {
            if (inputController.currentInputLayer==InputController.InputLayerType.PLAY_LAYER
                && inputController.GetKeyUp(InputAction.INTERACTION)) 
            {
                animator.SetBool("pressed", true);
                PerformAction(func);
            }else {
                animator.SetBool("pressed", true);
            }
        }
    }

    void Teleport(Vector3 targetPosition) {
        CharacterController characterController = player.GetComponent<CharacterController>();
    
        if (characterController != null) {
            characterController.enabled = false; 
        }
        player.transform.localPosition = targetPosition;
        if (characterController != null) {
            characterController.enabled = true;
        }
    }


    void Summon() {
        HiddenEnemy.SetActive(true);
    }

    void LoseHP () {
        Controller c = player.GetComponent<Controller>();
        if (c.isInvulnerable == false) {
            c.UpdateHP(c.HP - loseHpAmount);
        }else {
            return;
        }   
    }

    void PerformAction(ButtonFunctions f) {
        if (f == ButtonFunctions.TELEPORT) {
            TeleportTargetPosition = PlayerInitialPosition;
            Teleport(TeleportTargetPosition);
        } else if (f == ButtonFunctions.LOSE_HP) {
            LoseHP();
        } else if (f == ButtonFunctions.SUMMON) {
            Summon();
        } else if (f == ButtonFunctions.MOVE_ELEVATOR) {
            GameObject parent = transform.parent.gameObject;
            ElevatorController ec = elevator.GetComponent<ElevatorController>();
            float target = 0.0f;
            if (parent.name == "ElevatorButton1") {
                target = ec.GetInitialStop();
            } else if (parent.name == "ElevatorButton2") {
                target = ec.GetFirstStop();
            } else if (parent.name == "ElevatorButton3") {
                target = ec.GetFinalStop();
            }else if (gameObject.name == "button") {
                target = -19.85f;
            }
            move_elevator(target);
        }else if (f == ButtonFunctions.ODER) {
            ListenAndPress la = transform.parent.gameObject.transform.parent.GetComponent<ListenAndPress>();
            la.AfterPressing(transform.parent.name);
        }
    }

    void move_elevator(float target) {
        ElevatorController ec = elevator.GetComponent<ElevatorController>();
        ec.move(target);
    }

    public enum ButtonFunctions {
        TELEPORT,
        LOSE_HP,
        ODER,
        SUMMON,
        MOVE_ELEVATOR,
        NONE,
        
    }
}
