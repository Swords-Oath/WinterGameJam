using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public UnityEvent<Vector2> OnMovementInput;
    public UnityEvent OnFireOne;
    public UnityEvent OnFireTwo;

    [SerializeField] private InputActionReference movement, fireOne, fireTwo;

    private void FixedUpdate()
    {
        if (!PauseController.IsGamePaused)
        {
            OnMovementInput?.Invoke(movement.action.ReadValue<Vector2>().normalized);
        }
        
    }

    private void OnEnable()
    {
        fireOne.action.performed += PerformFireOne;
        fireTwo.action.performed += PerformFireTwo;
    }

    private void OnDisable()
    {
        fireOne.action.performed -= PerformFireOne;
        fireTwo.action.performed -= PerformFireTwo;
    }

    private void PerformFireOne(InputAction.CallbackContext obj)
    {
        OnFireOne?.Invoke();
    }

    private void PerformFireTwo(InputAction.CallbackContext obj)
    {
        OnFireTwo?.Invoke();
    }
}

