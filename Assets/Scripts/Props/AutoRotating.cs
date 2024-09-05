using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class AutoRotating : MonoBehaviour
{
    public float rotateSpeed = 1.0f;
    public Vector3 rotationAxis = Vector3.up;
    public Vector3 rotationAxisDelta = new Vector3(1, 1, 1);
    public bool isInverse = false;

    private Vector3 _rotationAxis;

    private void OnEnable()
    {
        _rotationAxis = rotationAxis;
    }

    private void Update()
    {
        transform.Rotate(rotationAxis, Time.deltaTime * rotateSpeed * (isInverse?-1:1));

        Quaternion delta = Quaternion.Euler(rotationAxisDelta * Time.deltaTime);
        Matrix4x4 mat = Matrix4x4.Rotate(delta);
        rotationAxis = mat * rotationAxis;
    }
}
