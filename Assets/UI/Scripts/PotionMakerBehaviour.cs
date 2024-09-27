using ExtremeExperiments;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PotionMakerBehaviour : MonoBehaviour
{
    public PotionType[] potions;
    private InputController inputController;
    private int currentSelect;
    private Workbench currentWorkbench;
    private PotionMaker potionMaker;

    private void Start()
    {
        inputController = InputController.GetInstance();
        potionMaker = GetComponentInParent<PotionMaker>();
    }

    public void SetCurrentWorkbench(Workbench workbench)
    {
        currentWorkbench = workbench;
        currentSelect = 0;
    }

    // Update is called once per frame
    void Update()
    {
        if(!potionMaker.isMakingPotion && inputController.GetKeyDown(InputAction.UI_SELECT_LEFT))
        {
            currentSelect = (currentSelect - 1 + potions.Length) % potions.Length;
            currentWorkbench.SendMessage("OnSelectPotion", potions[currentSelect]);
            SendMessageUpwards("OnSelectPotion", potions[currentSelect]);
        }
        else if (!potionMaker.isMakingPotion && inputController.GetKeyDown(InputAction.UI_SELECT_RIGHT))
        {
            currentSelect = (currentSelect + 1) % potions.Length;
            currentWorkbench.SendMessage("OnSelectPotion", potions[currentSelect]);
            SendMessageUpwards("OnSelectPotion", potions[currentSelect]);
        } else if(!potionMaker.isMakingPotion && inputController.GetKeyDown(InputAction.UI_CONFIRM))
        {
            SendMessageUpwards("OnMakingPotion");
        } else if(potionMaker.isMakingPotion && inputController.GetKeyUp(InputAction.UI_CONFIRM))
        {
            SendMessageUpwards("OnCancelMakingPotion");
        }
    }
}
