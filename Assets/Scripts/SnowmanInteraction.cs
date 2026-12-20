using UnityEngine;
using UnityEngine.Events;
using UnityEngine.InputSystem;

public class SnowmanInteraction : MonoBehaviour
{
    public UnityEvent OnInteract;

    [SerializeField] private InputActionReference interact;
    [SerializeField] GameObject interactNotice;
    [SerializeField] ItemPickup playerInventory;

    private GameObject snowmanObject;
    private bool playerInArea = false;

    private void Start()
    {
        snowmanObject = transform.GetChild(0).gameObject;
    }

    private void OnEnable()
    {
        interact.action.performed += PerformIntreraction;
    }

    private void OnDisable()
    {
        interact.action.performed -= PerformIntreraction;
    }

    private void PerformIntreraction(InputAction.CallbackContext obj)
    {
        if (playerInventory.CheckSnowSupply(3) && playerInArea)
        {
            OnInteract?.Invoke();
            SoundEffectManager.Play("Snowman");
            playerInArea = false;
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.tag == "GroundCheck" && !snowmanObject.activeSelf && playerInventory.CheckSnowSupply(3))
        {
            interactNotice.SetActive(true);
            playerInArea = true;
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        if (collision.tag == "GroundCheck" && !snowmanObject.activeSelf)
        {
            interactNotice.SetActive(false);
            playerInArea = false;
        }
    }
}
