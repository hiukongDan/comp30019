using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;

public class DeathSplash : MonoBehaviour
{
    private Controller controller;
    private Transform active;
    private InputController inputController;

    private void Start()
    {
        controller = FindFirstObjectByType<Controller>();
        controller.playerDieEvent.AddListener(onPlayerDie);

        active = transform.Find("Active");
    }

    void onPlayerDie()
    {
        StartCoroutine(doPlayerDieSplash());
    }

    IEnumerator doPlayerDieSplash()
    {
        active.gameObject.SetActive(true);

        // listen to key
        while(true)
        {
            if (Input.anyKeyDown)
            {
                SceneManager.LoadSceneAsync(SceneManager.GetActiveScene().name);
                break;
            }
            yield return null;
        }
    }

    
}
