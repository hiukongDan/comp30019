using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using TMPro;
using UnityEngine.SceneManagement;

public class LevelSelectionMenu : CommandMenu
{
    // Start, Left, Right, Info, Return to menu
    public MainMenu mainMenu;
    public GameObject levelSlotPref;

    public List<Sprite> levelScreenShots;
    public List<string> levelTitles;
    public List<string> levelDescriptions;

    private InputController inputController;
    private int currentLevelSelection;
    private Transform levelsParent;
    private Transform levelInfo;

    private readonly List<string> disableButtonList = new List<string>{ "Start", "Left", "Right", "Info" };

    protected new void Start()
    {
        base.Start();

        inputController = InputController.GetInstance();
        levelsParent = transform.Find("Active/Panels/Levels");
        levelInfo = transform.Find("Active/LevelInfo");
    }

    void OnStartEnter()
    {
        _updateHintMessage("START");
    }

    void OnStartExit()
    {
        _updateHintMessage("");
    }

    void OnStartPress()
    {
        if (levelsParent.childCount > 0)
        {
            _updateInteractable("all", false);
            inputController.OnSwitchInputLayer(InputController.InputLayerType.PLAY_LAYER);
            SceneManager.LoadSceneAsync($"level{currentLevelSelection + 1}_probulider");
        }
    }

    void OnLeftEnter()
    {
        _updateHintMessage("SELECT LEFT");
    }

    void OnLeftExit()
    {
        _updateHintMessage("");
    }

    void OnLeftPress()
    {
        if (PlayerPrefs.HasKey("Level"))
        {
            currentLevelSelection = (currentLevelSelection - 1 + PlayerPrefs.GetInt("Level")) % PlayerPrefs.GetInt("Level");
            OnUpdateLevelView();
            OnUpdateLevelDescription(false);
        }
    }

    void OnRightEnter()
    {
        _updateHintMessage("SELECT RIGHT");
    }

    void OnRightExit()
    {
        _updateHintMessage("");
    }

    void OnRightPress()
    {
        if (PlayerPrefs.HasKey("Level"))
        {
            currentLevelSelection = (currentLevelSelection + 1) % PlayerPrefs.GetInt("Level");
            OnUpdateLevelView();
            OnUpdateLevelDescription(false);
        }
    }

    void OnInfoEnter()
    {
        _updateHintMessage("INFORMATION");
    }

    void OnInfoExit()
    {
        _updateHintMessage("");
    }

    void OnInfoPress()
    {
        OnUpdateLevelDescription(true);
    }

    void OnReturnToMenuEnter()
    {
        _updateHintMessage("RETURN TO MAIN MENU");
    }

    void OnReturnToMenuExit()
    {
        _updateHintMessage("");
    }

    void OnReturnToMenuPress()
    {
        _updateActive(false);
        mainMenu?.SendMessage("OnActivate", true);
    }

    void OnIconEnter()
    {
        _updateHintMessage("LEVEL SELECTION");
    }

    void OnIconExit()
    {
        _updateHintMessage("");
    }

    void OnIconPress()
    {

    }

    public new void OnActivate(bool active)
    {
        base.OnActivate(active);

        if (PlayerPrefs.HasKey("Level"))
        {
            int level = PlayerPrefs.GetInt("Level");
            if (levelsParent.childCount < level)
            {
                for (int i = levelsParent.childCount; i < level; i++)
                {
                    createNewLevelSlot();
                }
            }

            foreach (string btn in disableButtonList)
            {
                _updateInteractable(btn, true);
            }
        } else
        {
            foreach (string btn in disableButtonList)
            {
                _updateInteractable(btn, false);
            }
        }

        currentLevelSelection = 0;
        onLevelSlotClick(currentLevelSelection);
        OnUpdateLevelDescription(false);
    }

    public void OnUpdateLevelView()
    {
        if (currentLevelSelection >= 0 && currentLevelSelection < levelsParent.childCount)
        {
            for (int i = 0; i < levelsParent.childCount; i++)
            {
                Transform child = levelsParent.GetChild(i);
                if (i == currentLevelSelection)
                {
                    child.GetComponentInChildren<Button>().OnSelect(null);
                } else
                {
                    child.GetComponentInChildren<Button>().OnDeselect(null);
                }
            }
        }
    }

    public void OnUpdateLevelDescription(bool active)
    {
        levelInfo.gameObject.SetActive(active);

        if (active && currentLevelSelection >= 0 && currentLevelSelection < levelsParent.childCount)
        {
            TMP_Text info = levelInfo.Find("Info").GetComponent<TMP_Text>();
            TMP_Text title = levelInfo.Find("Title").GetComponent<TMP_Text>();

            info.text = levelDescriptions[currentLevelSelection];
            title.text = levelTitles[currentLevelSelection];
        }
    }

    protected void onLevelSlotClick(int index)
    {
        currentLevelSelection = index;
        Debug.Log($"Select {index}");
        OnUpdateLevelView();
        OnUpdateLevelDescription(true);
    }


    private GameObject createNewLevelSlot()
    {
        GameObject slot = Instantiate(levelSlotPref);
        int index = levelsParent.childCount;
        slot.name = $"Level ({index})";
        slot.transform.SetParent(levelsParent, false);
        slot.transform.Find("Button").GetComponent<Button>().onClick.AddListener(() => onLevelSlotClick(index));
        return slot;
    }
}
