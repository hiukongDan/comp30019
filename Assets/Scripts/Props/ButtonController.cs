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


    void OnTriggerStay(Collider other) {
        if(other.tag == "Player" || other.tag == "PlayerBodyPart") {
            if (inputController.currentInputLayer==InputController.InputLayerType.PLAY_LAYER
                && inputController.GetKey(InputAction.INTERACTION)) 
            {
                animator.SetBool("pressed", true);
                PerformAction(func);
            }else {
                animator.SetBool("pressed", true);
            }
        }
    }

    void Teleport(Vector3 targetPosition) {
        player.transform.localPosition = targetPosition;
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
        }
    }

    public enum ButtonFunctions {
        TELEPORT,
        LOSE_HP,
        DRAINAGE,
        SUMMON,
        NONE,
        
    }
}
