using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;
using UnityEngine.SceneManagement;

public class PlayerController : MonoBehaviour
{
    public UnityEvent<Vector2> OnMovementInput;
    public UnityEvent OnFireOne;

    [SerializeField] private InputActionReference movement, fireOne;

    private void FixedUpdate()
    {
        OnMovementInput?.Invoke(movement.action.ReadValue<Vector2>().normalized);
    }

    private void OnEnable()
    {
        fireOne.action.performed += PerformFireOne;
    }

    private void OnDisable()
    {
        fireOne.action.performed -= PerformFireOne;
    }

    private void PerformFireOne(InputAction.CallbackContext obj)
    {
        OnFireOne?.Invoke();
    }
}

