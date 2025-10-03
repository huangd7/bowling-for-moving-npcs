using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class randomMove : MonoBehaviour
{
    public float speed = 2f;
    public float rangeX = 100f, rangeZ = 100f; 

    private Vector3 startingPosition;

    Vector3 dir;
    float t;

    void Start()
    {
        startingPosition = transform.position;
        PickDirection();
    }

    void Update()
    {
        t += Time.deltaTime;
        if (t > 2f) { PickDirection(); t = 0; }

        transform.position += dir * speed * Time.deltaTime;

        var pos = transform.position;

        pos.x = Mathf.Clamp(pos.x, startingPosition.x - rangeX, startingPosition.x + rangeX);

        pos.z = Mathf.Clamp(pos.z, startingPosition.z - rangeZ, startingPosition.z + rangeZ);

        transform.position = pos;
    }

    void PickDirection()
    {
        dir = new Vector3(Random.Range(-1f, 1f), 0, Random.Range(-1f, 1f)).normalized;
    }
}