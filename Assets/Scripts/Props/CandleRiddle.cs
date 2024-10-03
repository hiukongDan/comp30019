using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CandleRiddle : MonoBehaviour
{   

    public GameObject candle1;
    public GameObject candle2;
    public GameObject candle3;
    public GameObject candle4;

    public GameObject target;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {   
        Candle c1 = candle1.GetComponent<Candle>();
        Candle c2 = candle2.GetComponent<Candle>();
        Candle c3 = candle3.GetComponent<Candle>();
        Candle c4 = candle4.GetComponent<Candle>();
        if (c1.triggered && c2.triggered && c3.triggered && c4.triggered) {
            StartCoroutine(wait());
            
        }
    }

    IEnumerator wait() {
        yield return new WaitForSeconds(2.0f);
        target.SetActive(true);
    }
}
