using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ExtremeExperiments;

public class Illusion : MonoBehaviour
{
    public bool triggered = false;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    void OnTriggerEnter(Collider other) {
        if (other.tag == "projectile") {
            GameObject spore = other.gameObject;
            MovingForward mf = spore.GetComponent<MovingForward>();
            if (mf.SporeType == MushroomStatus.HYPNOSIS) {
                triggered = true;
            }
        }
    }
}
