using ExtremeExperiments;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Workbench : MonoBehaviour
{
    public float CameraTransitionSpeed = 1.0f;

    private bool playerInside = false;
    private bool transitioning = false;
    private InputController inputController;
    private GameHUD gameHUD;
    private PotionMaker potionMaker;

    private void Start()
    {
        inputController = InputController.GetInstance();
        gameHUD = GameObject.Find("/Canvas/GameHUD").GetComponent<GameHUD>();
        potionMaker = GameObject.Find("Canvas/PotionMaker").GetComponent<PotionMaker>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "Player")
        {
            playerInside = true;
            setInteractionHint();
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.tag == "Player")
        {
            playerInside = false;
            gameHUD.SendMessage("OnUpdateHint", "");
        }
    }

    private void Update()
    {
        if (playerInside
            && !transitioning
            && inputController.currentInputLayer==InputController.InputLayerType.PLAY_LAYER
            && inputController.GetKeyDown(InputAction.INTERACTION))
        {
            transitioning = true;
            StartCoroutine(doTransitToWorkbench());
        } else if(playerInside
            && inputController.currentInputLayer==InputController.InputLayerType.UI_LAYER
            && inputController.GetKeyDown(InputAction.UI_RETURN))
        {
            setInteractionHint();
            setPotionCameraActive(false);
            setPotionMakerUI(true);
            inputController.OnSwitchInputLayer(InputController.InputLayerType.PLAY_LAYER);
            transitioning = false;
        }
    }

    private void setInteractionHint()
    {
        gameHUD.SendMessage("OnUpdateHint", $"{inputController.GetInputActionKeyCode(InputAction.INTERACTION)} - Use Workbench");
    }

    private void setPotionBrewHint()
    {
        gameHUD.SendMessage("OnUpdateHint", $"{inputController.GetInputActionKeyCode(InputAction.UI_RETURN)} - Exit Workbench");
    }

    private void setPotionCameraActive(bool active)
    {
        transform.Find("Alive/Camera").gameObject.SetActive(active);
    }

    private void setPotionMakerUI(bool active)
    {
        potionMaker.transform.Find("Active").gameObject.SetActive(active);
        potionMaker.transform.Find("Active").GetComponent<PotionMakerBehaviour>().SetCurrentWorkbench(active?this:null);
    }

    private IEnumerator doTransitToWorkbench()
    {
        Transform potionCamera = transform.Find("Alive/Camera");
        Vector3 position = potionCamera.position;
        Vector3 startPosition = Camera.main.transform.position;
        Quaternion rotation = potionCamera.rotation;
        Quaternion startRotation = Camera.main.transform.rotation;

        inputController.SetEnableInput(false);
        setPotionCameraActive(true);
        gameHUD.SendMessage("OnUpdateHint", "");
        potionCamera.position = startPosition;
        potionCamera.rotation = startRotation;
        float elapse = 0;
        while (potionCamera.position != position)
        {
            elapse += Time.deltaTime * CameraTransitionSpeed;
            potionCamera.position = Vector3.Lerp(startPosition, position, elapse);
            potionCamera.rotation = Quaternion.Lerp(startRotation, rotation, elapse);
            yield return null;
        }
        potionCamera.position = position;
        potionCamera.rotation = rotation;
        setPotionBrewHint();
        inputController.OnSwitchInputLayer(InputController.InputLayerType.UI_LAYER);
        inputController.SetEnableInput(true);
        setPotionMakerUI(true);
    }

    public void OnSelectPotion(PotionType potionType)
    {
        Transform potion = transform.Find($"Alive/{potionType.ToString()}");
        Debug.Log("Selected potion: " + potion.name);
    }

}
