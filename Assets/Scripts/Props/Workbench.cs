using ExtremeExperiments;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Events;

public class Workbench : MonoBehaviour
{
    public float CameraTransitionSpeed = 1.0f;
    public Vector3 ArrowOffset = new Vector3(0, 0.1f, 0);

    public UnityEvent WorkbenchEnterEvent;
    public UnityEvent WorkbenchExitEvent;

    private bool playerInside = false;
    private bool transitioning = false;
    private InputController inputController;
    private GameHUD gameHUD;
    private PotionMaker potionMaker;
    private Transform currentSelectedPotion;
    private Material matOutline;
    private List<Material> materialList;

    private void Start()
    {
        inputController = InputController.GetInstance();
        gameHUD = GameObject.Find("/Canvas/GameHUD").GetComponent<GameHUD>();
        potionMaker = GameObject.Find("Canvas/PotionMaker").GetComponent<PotionMaker>();
        matOutline = Resources.Load<Material>("Materials/Props/Mat_Outline");
        materialList = new List<Material>();

        WorkbenchEnterEvent.AddListener(OnWorkbenchEnter);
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
            setPotionMakerUI(false);
            inputController.OnSwitchInputLayer(InputController.InputLayerType.PLAY_LAYER);
            transitioning = false;
            WorkbenchExitEvent.Invoke();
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

    private void SetIndicator(Transform potion)
    {
        SetIndicatorActive(false);
        currentSelectedPotion = potion;
        SetIndicatorActive(true);
    }

    private void SetIndicatorActive(bool active)
    {
        // outline
        if (currentSelectedPotion != null)
        {
            Transform bottle = currentSelectedPotion.Find("PotionBottle");
            MeshRenderer mr = bottle.GetComponent<MeshRenderer>();
            if (active)
            {
                if (mr.materials.Length == 1)
                {
                    mr.GetMaterials(materialList);
                    materialList.Add(matOutline);
                    mr.SetMaterials(materialList);
                    materialList.Clear();
                }
            } else
            {
                if (mr.materials.Length == 2)
                {
                    mr.GetMaterials(materialList);
                    materialList.RemoveAt(1);
                    mr.SetMaterials(materialList);
                    materialList.Clear();
                }
            }
        }

        // arrow
        Transform arrow = transform.Find("Alive/Arrow");
        if (arrow != null)
        {
            arrow.gameObject.SetActive(active);

            if (currentSelectedPotion != null)
            {
                arrow.position = currentSelectedPotion.position + ArrowOffset;
            }
        }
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
        
        WorkbenchEnterEvent.Invoke();
    }

    public void OnSelectPotion(PotionType potionType)
    {
        Transform potion = transform.Find($"Alive/{potionType.ToString()}");
        SetIndicator(potion);
    }

    public void OnWorkbenchEnter()
    {
        setPotionBrewHint();
        inputController.OnSwitchInputLayer(InputController.InputLayerType.UI_LAYER);
        inputController.SetEnableInput(true);
        setPotionMakerUI(true);
        currentSelectedPotion = null;
        OnSelectPotion(PotionType.HEALING_POTION);
        potionMaker.SendMessage("OnSelectPotion", PotionType.HEALING_POTION);
    }

}
