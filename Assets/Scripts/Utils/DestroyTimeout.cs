using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class DestroyTimeout : MonoBehaviour
{
    public float duration;
    // Start is called before the first frame update
    void Start()
    {
        GameObject.Destroy(gameObject, duration);
    }
}
