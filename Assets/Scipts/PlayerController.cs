using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    //Declares the Rigidbody variable
    private Rigidbody playerRb;

    public bool isOnGround = true;

    public float jumpForce;

    //Declare a public variable to control the gravity in the scene
    public float gravityModifier;

    void Start()
    {
        playerRb = GetComponent<Rigidbody>();

        //Update scene gravity
        Physics.gravity *= gravityModifier;
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space) && isOnGround)
        {
            //Makes the player jump through a boost from the ForceMode.Impulse
            //But jumps out of frame
            playerRb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

            isOnGround = false;
        }
    }

    private void OnCollisionEnter(Collision collision)
    {
        isOnGround = true;
    }
}
