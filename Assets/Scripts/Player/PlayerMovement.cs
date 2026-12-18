using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerMovement : MonoBehaviour
{
    public float movementSpeed = 1f;

    Rigidbody2D rbody;

    private void Awake()
    {
        rbody = GetComponent<Rigidbody2D>();
    }

    public void PlayerMove(Vector2 movementInput)
    {
        Vector2 currentPos = rbody.position;
        Vector2 inputVector = Vector2.ClampMagnitude(movementInput, 1);
        Vector2 rotatedInput = new Vector2(
            inputVector.x + inputVector.y,
            inputVector.y - inputVector.x
        ).normalized;
        Vector2 movement = rotatedInput * movementSpeed;
        Vector2 newPos = currentPos + movement * Time.fixedDeltaTime;
        if(movementInput != Vector2.zero) rbody.MovePosition(newPos);
    }

}
