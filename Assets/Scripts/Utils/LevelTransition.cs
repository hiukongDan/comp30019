using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using ExtremeExperiments;

public class LevelTransition : MonoBehaviour
{   
    public GameObject Player;
    private Inventory inventory;
    private InputController inputController;
    // Start is called before the first frame update
    void Start()
    {
        inventory = Player.GetComponent<InventoryManager>().inventory;
        inputController = InputController.GetInstance();
    }
    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerStay(Collider other) {
        if(other.tag == "Player" || other.tag == "PlayerBodyPart") {
            if (inputController.currentInputLayer == InputController.InputLayerType.PLAY_LAYER &&
                 inputController.GetKey(InputAction.INTERACTION)) 
            {   
                if (HasEnoughSpore()) {
                    inventory.ConsumeIngredient(IngredientType.LADYBUG_SPORE, 4);
                    inventory.ConsumeIngredient(IngredientType.HORNSHROOM_SPORE, 3);
                    inventory.ConsumeIngredient(IngredientType.WISDOM, 2);
                    SceneManager.LoadScene("level2_probuilder");
                }
            }
        }
    }

    private bool HasEnoughSpore() {
        bool FourInitialLafyBug = false;
        bool ThreeInitialHorn = false;
        bool TwoNourishmentHorn = false;
        if (inventory.IsIngredientAvailable(IngredientType.LADYBUG_SPORE, 4)) {
            FourInitialLafyBug = true;
        }
        if (inventory.IsIngredientAvailable(IngredientType.HORNSHROOM_SPORE, 3)) {
            ThreeInitialHorn = true;
        }
        if (inventory.IsIngredientAvailable(IngredientType.WISDOM, 2)) {
            TwoNourishmentHorn = true;
        }
        return FourInitialLafyBug && ThreeInitialHorn && TwoNourishmentHorn;
    }
}

