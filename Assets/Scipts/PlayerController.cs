using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    public bool gameOver = false;

    //Declares the Rigidbody variable
    private Rigidbody playerRb;

    public bool isOnGround = true;

    public float jumpForce;

    //Declare a public variable to control the gravity in the scene
    public float gravityModifier;

    //declaration of player animations
    private Animator playerAnim;

    void Start()
    {
        playerRb = GetComponent<Rigidbody>();
        playerAnim = GetComponent<Animator>();

        //Update scene gravity
        Physics.gravity *= gravityModifier;
    }

    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Space) && isOnGround && !gameOver)
        {
            //Makes the player jump through a boost from the ForceMode.Impulse
            //But jumps out of frame
            playerRb.AddForce(Vector3.up * jumpForce, ForceMode.Impulse);

            isOnGround = false;
            playerAnim.SetTrigger("Jump_trig");
        }
    }

    //If-else statement to test if player collided with the "Ground" or an "Obstacle"
    private void OnCollisionEnter(Collision collision)
    {

        //If they collided with the "Ground", set isOnGround = true 
        if(collision.gameObject.CompareTag("Ground"))
        {
            isOnGround = true;
        }

        //and if they collide with an "Obstacle", set gameOver = true
        else if(collision.gameObject.CompareTag("Obstacle"))
        {
            gameOver = true;
            Debug.Log("Game Over!");

            playerAnim.SetBool("Death_b", true);
            playerAnim.SetInteger("DeathType_int", 1);
        }
    }
}
