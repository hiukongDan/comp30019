using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using TMPro;

public class GameHUD : MonoBehaviour
{
    private TMP_Text m_hint;

    void Start()
    {
        m_hint = transform.Find("Alive/Hint").GetComponent<TMP_Text>();
    }

    void OnUpdateHint(string hint)
    {
        m_hint.text = hint;
    }

    
}
