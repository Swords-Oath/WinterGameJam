using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Unity.U2D.Physics.PhysicsQuery;

public class PlayerMovement : MonoBehaviour
{
    public float movementSpeed = 1f;

    Rigidbody2D rbody;
    Vector2 previousDir = new Vector2();
    private bool playingFootsteps = false;
    public float footStepSpeed = 0.5f;

    private void Awake()
    {
        rbody = GetComponent<Rigidbody2D>();
    }

    void Update()
    {
        if (PauseController.IsGamePaused)
        {
            StopFootsteps();
        }

        /*if(rbody.velocity.magnitude > 0 && !playingFootsteps)
        {
            StartFootsteps();
        }
        else if (rbody.velocity.magnitude == 0)
        {
            StopFootsteps();
        }*/
    }

    public void PlayerMove(Vector2 movementInput)
    {
        // Zero out the older axis when both are held
        if (movementInput.x != 0f && movementInput.y != 0f)
        {
            StartFootsteps();
            if (previousDir.x != 0f)
                movementInput.x = 0f;
            else movementInput.y = 0f;
        }
        else
        {
            previousDir = movementInput;
            
        }

            Vector2 currentPos = rbody.position;
        Vector2 inputVector = Vector2.ClampMagnitude(movementInput, 1);

        // Adjust movement by a 45 degree angle
        Vector2 rotatedInput = new Vector2(
            inputVector.x + inputVector.y,
            (inputVector.y - inputVector.x) * 0.5f
        ).normalized;

        Vector2 movement = rotatedInput * movementSpeed;
        Vector2 newPos = currentPos + movement * Time.fixedDeltaTime;
        if (movementInput != Vector2.zero)
        {
            rbody.MovePosition(newPos);
            StartFootsteps();
        }
        else
        {
            StopFootsteps();
        }
    }

    void StartFootsteps()
    {
        playingFootsteps = true;
        InvokeRepeating(nameof(PlayFootstep), 0f, footStepSpeed);
    }
    
    void StopFootsteps()
    {
        playingFootsteps = false;
        CancelInvoke(nameof(PlayFootstep));
    }

    void PlayFootstep()
    {
        SoundEffectManager.Play("Footstep");
    }
}
