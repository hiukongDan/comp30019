
using ExtremeExperiments;
using System;
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;


public class PotionController : MonoBehaviour
{
    public Inventory inventory;

    private InputController inputController;
    private Controller controller;


    public int currentSelection { get; private set; }

    public UnityEvent selectPotionEvent;
    public UnityEvent tryUsingPotionFailEvent;

    private void Start()
    {
        inputController = InputController.GetInstance();
        controller = FindAnyObjectByType<Controller>();

        currentSelection = 0;

        StartCoroutine(doLateStart());
    }

    void Update()
    {
        if (inputController.currentInputLayer == InputController.InputLayerType.PLAY_LAYER)
        {
            if (inputController.GetKeyDown(InputAction.USE_ITEM))
            {
                if (currentSelection < inventory.potions.Count
                    && inventory.potions.ElementAt(currentSelection).Value > 0)
                {
                    inventory.ConsumePotion(inventory.potions.ElementAt(currentSelection).Key, 1);
                    consumePotion(inventory.potions.ElementAt(currentSelection).Key);
                } else
                {
                    tryUsingPotionFailEvent.Invoke();
                }
            }
            else if (inputController.GetKeyDown(InputAction.CHANGE_POTION_LEFT))
            {
                if (inventory.potions.Count > 0)
                {
                    currentSelection = (currentSelection + inventory.potions.Count - 1) % inventory.potions.Count;
                    selectPotionEvent.Invoke();
                }
            }
            else if (inputController.GetKeyDown(InputAction.CHANGE_POTION_RIGHT))
            {
                if (inventory.potions.Count > 0)
                {
                    currentSelection = (currentSelection + 1) % inventory.potions.Count;
                    selectPotionEvent.Invoke();
                }
            }
        }
    }

    IEnumerator doLateStart()
    {
        yield return null;
        selectPotionEvent.Invoke();
    }

    void consumePotion(PotionType type)
    {
        switch(type)
        {
            case PotionType.HEALING_POTION:
                controller.UpdateHP(controller.HP + 1);
                break;
            case PotionType.POISON_POTION:
                break;
            case PotionType.FREEZING_POTION:
                break;
            case PotionType.FEAR_POTION:
                break;
            case PotionType.ST_QUENTINS_ELIXIR:
                break;
            case PotionType.BAYLOCKS_ELIXIR:
                break;
            default:
                break;
        }
    }
}
