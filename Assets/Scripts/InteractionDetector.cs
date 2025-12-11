using UnityEngine;
using UnityEngine.InputSystem;

public class InteractionDetector : MonoBehaviour
{
    private IInteractable interactableInRange = null;
    public GameObject interactionIcon;   // có cũng được, không có cũng được

    void Start()
    {
        if (interactionIcon != null)
            interactionIcon.SetActive(false);
    }

    public void OnInteract(InputAction.CallbackContext context)
    {
        if (!context.performed) return;

        if (interactableInRange != null)
        {
            Debug.Log("InteractionDetector: Interact với " +
                      ((MonoBehaviour)interactableInRange).name);
            // ❗ Luôn gọi Interact, để từng object tự kiểm tra logic của nó
            interactableInRange.Interact();
        }
        else
        {
            Debug.Log("InteractionDetector: Không có object nào trong tầm.");
        }
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        Debug.Log("InteractionDetector: Enter " + collision.name);

        // KHÔNG check CanInteract ở đây nữa
        if (collision.TryGetComponent(out IInteractable interactable))
        {
            interactableInRange = interactable;

            if (interactionIcon != null)
                interactionIcon.SetActive(true);     // hoặc để luôn true
        }
    }

    private void OnTriggerExit2D(Collider2D collision)
    {
        Debug.Log("InteractionDetector: Exit " + collision.name);

        if (collision.TryGetComponent(out IInteractable interactable) &&
            interactable == interactableInRange)
        {
            interactableInRange = null;

            if (interactionIcon != null)
                interactionIcon.SetActive(false);
        }
    }
}
