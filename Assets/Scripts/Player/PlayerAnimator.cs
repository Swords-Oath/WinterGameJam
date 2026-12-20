using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

[RequireComponent(typeof(Animator))]
public class PlayerAnimator : MonoBehaviour
{
    Animator playerAnim;
    Vector2 moveDirection = Vector2.zero;
    Vector2 previousDir = new Vector2();

    [SerializeField] bool Idle;     // Used for keeping track of Player Idle State

    private void Awake()
    {
        playerAnim = GetComponent<Animator>();      // Set the Player Animator
    }

    public void PlayerAnimMove(Vector2 movedir)
    {
        // Set Idle if Not Moving & Idle not TRUE
        if (movedir == Vector2.zero && !Idle)
        {
            playerAnim.SetBool("Walking", false);       // Set Walking to FALSE

            Idle = true;        // Idle to TRUE
        }
        // Set Idle False if Moving
        else if (movedir != Vector2.zero)
        {
            playerAnim.SetBool("Walking", true);        // Set Walking to TRUE
                
            Idle = false;       // Idle to FALSE

            // Zero out the older axis when both are held
            if (movedir.x != 0f && movedir.y != 0f)
            {
                if (previousDir.x != 0f)
                    movedir.x = 0f;
                else movedir.y = 0f;
            }
            else
            {
                previousDir = movedir;
            }

            // Set facing direction
            moveDirection = movedir;

            // Sets movement direction values in player animator
            playerAnim.SetFloat("X", moveDirection.x);
            playerAnim.SetFloat("Y", moveDirection.y);
        }
    }

    public void PlayerAnimAttack()
    {
        playerAnim.SetTrigger("Attacking");        // Trigger Attacking Animation
    }

    public string PlayerFacingDirection()
    {
        switch(moveDirection.x)
        {
            case 1:
                return "Left";
            case -1:
                return "Right";
        }
        switch (moveDirection.y)
        {
            case 1:
                return "Down";
            case -1:
                return "Up";
        }
        return null;
    } 
       
}
