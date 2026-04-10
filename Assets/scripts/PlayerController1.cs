using UnityEngine;
using System.Collections;
using System.Collections.Generic;

public class PlayerController1 : MonoBehaviour
{
    private float turnSpeed = 45.0f;
    private float horizontalInput;
    private float forwardInput;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        horizontalInput = Input.GetAxis("Horizontal");
        forwardInput = Input.GetAxis("Vertical");


        //move the vehicle forward
        transform.Translate(Vector3.forward * Time.deltaTime * 10 * forwardInput);
        transform.Rotate(Vector3.up, Time.deltaTime * turnSpeed * horizontalInput);
    }
}
