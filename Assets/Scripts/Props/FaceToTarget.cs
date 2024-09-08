using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FaceToTarget : MonoBehaviour
{
    public Transform target;

    void Update()
    {
        if (target != null)
        {
            Vector3 dir = target.position - transform.position;
            dir.Normalize();
            Quaternion rot = Quaternion.LookRotation(dir, Vector3.up);
            transform.rotation = rot;
        }    
    }
}
