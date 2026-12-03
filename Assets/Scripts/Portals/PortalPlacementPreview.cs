using UnityEngine;
using TMPro;

[DisallowMultipleComponent]
public sealed class PortalPlacementPreview : MonoBehaviour
{
    [SerializeField] private PortalPlacementInput placementInput;
    [SerializeField] private Transform previewTransform;
    [SerializeField] private Renderer[] previewRenderers;
    [SerializeField] private Material validMaterial;
    [SerializeField] private Material invalidMaterial;
    [SerializeField] private float invalidSurfaceOffset = 0.02f;
    [SerializeField] private TMP_Text statusText;
    [SerializeField] private bool hideOnUnplaceableSurface;

    private void LateUpdate()
    {
        if (placementInput == null || !placementInput.CanPlacePortals ||
            placementInput.PlacementService == null || !placementInput.TryGetAimHit(out RaycastHit hit))
        {
            SetStatus(string.Empty);
            SetVisible(false);
            return;
        }

        PortalPlacementCheck check = placementInput.PlacementService.CheckPlacement(
            placementInput.ActiveSlot, hit, placementInput.IsOutOfRange(hit));

        if (hideOnUnplaceableSurface && check.Failure == PortalPlacementFailure.MissingSurface)
        {
            SetStatus(string.Empty);
            SetVisible(false);
            return;
        }

        SetStatus(check.Failure switch
        {
            PortalPlacementFailure.OutOfRange => "OUT OF RANGE - MOVE CLOSER",
            PortalPlacementFailure.NoPlacementsRemaining => "NO PLACEMENTS LEFT - R TO RESTART",
            _ => string.Empty
        });

        if (previewTransform != null)
        {
            Vector3 position = check.Failure == PortalPlacementFailure.MissingSurface
                ? hit.point + hit.normal * invalidSurfaceOffset
                : check.Pose.position;
            previewTransform.SetPositionAndRotation(position, check.Pose.rotation);
        }

        SetMaterial(check.IsValid ? validMaterial : invalidMaterial);
        SetVisible(true);
    }

    private void OnDisable()
    {
        SetStatus(string.Empty);
        SetVisible(false);
    }

    private void SetStatus(string message)
    {
        if (statusText != null && statusText.text != message)
        {
            statusText.text = message;
        }
    }

    private void OnValidate()
    {
        invalidSurfaceOffset = Mathf.Max(0f, invalidSurfaceOffset);
    }

    private void SetVisible(bool visible)
    {
        if (previewRenderers == null)
        {
            return;
        }

        foreach (Renderer previewRenderer in previewRenderers)
        {
            if (previewRenderer != null)
            {
                previewRenderer.enabled = visible;
            }
        }
    }

    private void SetMaterial(Material material)
    {
        if (material == null || previewRenderers == null)
        {
            return;
        }

        foreach (Renderer previewRenderer in previewRenderers)
        {
            if (previewRenderer != null)
            {
                previewRenderer.sharedMaterial = material;
            }
        }
    }
}
