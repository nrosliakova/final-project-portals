using UnityEngine;

[RequireComponent(typeof(Collider))]
public class CleanUpField : MonoBehaviour
{
    [SerializeField] private PortalPlacementService portalService;
    [SerializeField] private LayerMask triggerLayers;
    private Collider fieldCollider;

    private void Awake()
    {
        fieldCollider = GetComponent<Collider>();
    }

    private void OnTriggerEnter(Collider other)
    {
        if ((triggerLayers.value & (1 << other.gameObject.layer)) != 0)
        {
            ClearPortals();
        }
    }

    public void ClearPortals()
    {
        if (portalService != null)
        {
            portalService.ResetPlacement();
        }
    }
}
