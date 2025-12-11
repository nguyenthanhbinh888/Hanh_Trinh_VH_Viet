using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerInteractionRelay : MonoBehaviour
{
    // Kéo InteractionDetector (object con hoặc object riêng) vào đây trong Inspector
    public InteractionDetector interactionDetector;

    // HÀM NÀY CHÍNH LÀ HÀM PlayerInput GỌI TỚI
    public void OnInteract(InputAction.CallbackContext context)
    {
        if (context.performed && interactionDetector != null)
        {
            interactionDetector.OnInteract(context);
        }
    }
}
