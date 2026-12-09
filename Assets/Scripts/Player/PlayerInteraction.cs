using Door_Button;
using UnityEngine;
using UnityEngine.InputSystem;

namespace Player
{
    /// <summary>
    /// Handles the E key for IInteractable objects the player is looking at.
    /// Does nothing while the player is holding an object (E drops it instead).
    /// </summary>
    public class PlayerInteraction : MonoBehaviour
    {
        [SerializeField] private Camera playerCamera;
        [SerializeField] private float interactDistance = 3f;

        private PlayerPickup pickup;

        // PlayerPickup may drop the object earlier in the same frame as the E press
        private bool heldLastFrame;

        private void Awake()
        {
            pickup = GetComponent<PlayerPickup>();
        }

        private void Update()
        {
            if (heldLastFrame || (pickup != null && pickup.IsHoldingObject)) return;
            if (Keyboard.current == null || !Keyboard.current.eKey.wasPressedThisFrame) return;

            if (Physics.Raycast(playerCamera.transform.position, playerCamera.transform.forward,
                    out RaycastHit hit, interactDistance, ~0, QueryTriggerInteraction.Ignore)
                && hit.collider.GetComponentInParent<IInteractable>() is { } interactable)
            {
                interactable.Interact();
            }
        }

        private void LateUpdate()
        {
            heldLastFrame = pickup != null && pickup.IsHoldingObject;
        }
    }
}
