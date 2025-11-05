using System;
using UnityEngine;

public class ScalarPosition : MonoBehaviour
{
    [SerializeField] float step = 0.1f;
    public float scalar = 1;
    Vector3 startpos;

    void Update()
    {

        if (Input.GetKeyDown(KeyCode.W))
        {
            scalar += step;
            UpdateScale();

        }

        if (Input.GetKeyDown(KeyCode.S))
        {
            scalar -= step;    
            UpdateScale();
        }
        transform.position = startpos * scalar;
    }

    void UpdateScale()
    {
        transform.localScale = new Vector3(scalar, scalar, scalar);
    }



}
