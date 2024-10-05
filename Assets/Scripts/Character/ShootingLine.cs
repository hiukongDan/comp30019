using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ShootingLineRenderer : MonoBehaviour
{
    public LineRenderer lineRenderer;
    public Transform lineOrigin; // Reference to the empty GameObject
    public float maxDistance = 100f; // Maximum shooting distance
    public LayerMask hitLayer; // Collision layer
    public float dashLength = 0.5f; 
    public float gapLength = 0.5f;  

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.startWidth = 0.1f; 
        lineRenderer.endWidth = 0.1f;
    }

    void Update()
    {
        DrawShootingLine();
    }

    void DrawShootingLine()
    {
        if (lineOrigin == null)
            return; // Ensure lineOrigin is assigned

        Vector3 start = lineOrigin.position; // Use lineOrigin's position
        Vector3 direction = lineOrigin.forward; // Use lineOrigin's forward direction
        Vector3 end = start + direction * maxDistance; // Calculate endpoint

        // Raycast to find the hit point 
        RaycastHit hit;
        if (Physics.Raycast(start, direction, out hit, maxDistance, hitLayer))
        {
            end = hit.point; // Use the hit point if a collision is detected
        }


        float totalLength = Vector3.Distance(start, end);
        int dashCount = Mathf.FloorToInt(totalLength / (dashLength + gapLength));

        lineRenderer.positionCount = dashCount * 2;

        for (int i = 0; i < dashCount; i++)
        {
            lineRenderer.SetPosition(i * 2, start + direction * (i * (dashLength + gapLength)));
            lineRenderer.SetPosition(i * 2 + 1, start + direction * (i * (dashLength + gapLength) + dashLength));
        }
    }
}