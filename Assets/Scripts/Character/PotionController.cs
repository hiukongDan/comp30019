
using System.Collections;
using System.Linq;
using UnityEngine;
using UnityEngine.Events;


public class PotionController : MonoBehaviour
{
    public Inventory inventory;

    private InputController inputController;

    public int currentSelection { get; private set; }

    public UnityEvent consumePotionEvent;
    public UnityEvent selectPotionEvent;
    public UnityEvent tryUsingPotionFailEvent;

    private void Start()
    {
        inputController = InputController.GetInstance();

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
                    consumePotionEvent.Invoke();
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
}
