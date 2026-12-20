using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using static Unity.U2D.Physics.PhysicsQuery;

public class PlayerMovement : MonoBehaviour
{
    public float movementSpeed = 1f;

    Rigidbody2D rbody;
    Vector2 previousDir = new Vector2();
    //private bool playingFootsteps = false;
    //public float footstepSpeed = 5f;
    //private Vector3 lastPosition;

    private void Awake()
    {
        rbody = GetComponent<Rigidbody2D>();
    }

    private void Start()
    {
        //lastPosition = transform.position;
    }

    void Update()
    {
        /*if (PauseController.IsGamePaused)
        {
            StopFootsteps();
        }
        
        float distanceMoved = (transform.position - lastPosition).sqrMagnitude;

        bool isMoving = distanceMoved > 0.0001f;

        lastPosition = transform.position;

        if(isMoving && !playingFootsteps)
        {
            StartFootsteps();
        }
        else
        {
            StopFootsteps();
        }*/
    }

    public void PlayerMove(Vector2 movementInput)
    {
        // Zero out the older axis when both are held
        if (movementInput.x != 0f && movementInput.y != 0f)
        { 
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
        }
        
    }

    /*void StartFootsteps()
    {
        playingFootsteps = true;
        InvokeRepeating(nameof(PlayFootstep), 0f, footstepSpeed);
    }
    
    void StopFootsteps()
    {
        playingFootsteps = false;
        CancelInvoke(nameof(PlayFootstep));
    }

    void PlayFootstep()
    {
        SoundEffectManager.Play("Footstep");
    }*/
}
