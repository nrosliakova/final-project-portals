using UnityEngine;

namespace Door_Button
{
    [DisallowMultipleComponent]
    public sealed class PortalRemovalDoor : MonoBehaviour
    {
        [SerializeField] private PortalPlacementService portalService;
        [SerializeField] private DoorInput doorInput;

        private void OnEnable()
        {
            portalService.PortalRemoved += Open;
        }

        private void OnDisable()
        {
            portalService.PortalRemoved -= Open;
        }

        private void Open()
        {
            doorInput.SetActive(true);
        }
    }
}
