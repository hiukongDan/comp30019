using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class InventoryUIBehaviour : MonoBehaviour
{
    private InputController inputController;
    private void Start()
    {
        inputController = InputController.GetInstance();
    }


    void Update()
    {
        if (inputController.currentInputLayer == InputController.InputLayerType.INVENTORY_LAYER)
        {
            if (inputController.GetKeyDown(InputAction.UI_SELECT_LEFT))
            {

            } else if(inputController.GetKeyDown(InputAction.UI_SELECT_RIGHT))
            {

            } else if(inputController.GetKeyDown(InputAction.UI_SELECT_UP))
            {

            } else if(inputController.GetKeyDown(InputAction.UI_SELECT_DOWN))
            {

            } else if(inputController.GetKeyDown(InputAction.UI_RETURN)) {
                SendMessageUpwards("OnCloseInventory");
            }
        }
    }
}
