using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class SpaceShipAi : MonoBehaviour
{
    public float speed = 10f;

    public float turnSpeed = 100f;

    public LayerMask obstacleLayer;

    public float rayDistance = 10f;

    private Vector3 currentDirection;
    
    
    void Start()
    {
        currentDirection = transform.forward;
    }

    
    void Update()
    {
        DetectObstacle();
        MoveForward();
    }

    void DetectObstacle()
    {
        Ray ray = new Ray(transform.position, transform.forward);
        if (Physics.Raycast(ray, out RaycastHit hit, rayDistance, obstacleLayer))
        {
            Vector3 avoidDirection = Vector3.Cross(hit.normal, Vector3.up);
            currentDirection = Vector3.Lerp(currentDirection, avoidDirection, Time.deltaTime * turnSpeed);
        }
        else 
        {
            currentDirection = Vector3.Lerp(currentDirection, transform.forward, Time.deltaTime * turnSpeed);
        }
    }
    void MoveForward()
    {
        transform.position += currentDirection.normalized * speed * Time.deltaTime;
        transform.rotation = Quaternion.LookRotation(currentDirection);
    }
}
