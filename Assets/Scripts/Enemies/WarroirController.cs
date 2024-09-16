using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using ExtremeExperiments;

public class WarroirController : MonoBehaviour
{   
    public GameObject player;
    public Animator animator;

    public float speed = 4.0f;
    public float atk = 1.5f;
    public MushroomStatus status = MushroomStatus.INITIAL;

    public GameObject ItemSpore;

    void Start()
    {
        animator = gameObject.GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
