using UnityEngine;

namespace Door_Button
{
    [DisallowMultipleComponent]
    public sealed class PortalRemovalDoor : BaseInput
    {
        [SerializeField] private PortalPlacementService portalService;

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
            SetActive(true);
        }
    }
}
