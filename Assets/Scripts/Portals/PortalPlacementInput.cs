using System;
using Managers;
using Player;
using UnityEngine;
using UnityEngine.InputSystem;

[DisallowMultipleComponent]
public sealed class PortalPlacementInput : MonoBehaviour
{
    [SerializeField] private Camera playerCamera;
    [SerializeField] private PortalPlacementService placementService;
    [SerializeField] private float maxDistance = 20f;
    [SerializeField, Min(0f)] private float aimDistance;
    [SerializeField] private bool allowRemoval;
    [SerializeField] private LayerMask raycastMask = ~0;
    [SerializeField] private AudioClip placementSuccessClip;
    [SerializeField] private AudioClip placementFailureClip;

    private PlayerPickup playerPickup;

    private float AimRayLength => Mathf.Max(aimDistance, maxDistance);
    public PortalPlacementService PlacementService => placementService;
    public PortalSlot ActiveSlot { get; private set; } = PortalSlot.Blue;
    public event Action<PortalPlacementFailure> PlacementAttempted;
    public bool CanPlacePortals => isActiveAndEnabled &&
        (playerPickup == null || !playerPickup.IsHoldingObject);

    private void Awake()
    {
        playerPickup = GetComponent<PlayerPickup>();
    }

    private void LateUpdate()
    {
        if (!CanPlacePortals)
        {
            return;
        }

        if (allowRemoval && Keyboard.current != null && Keyboard.current.xKey.wasPressedThisFrame)
        {
            TryRemoveAimedPortal();
            return;
        }

        if (Mouse.current == null)
        {
            return;
        }

        if (Mouse.current.leftButton.wasPressedThisFrame)
        {
            ActiveSlot = PortalSlot.Blue;
        }

        if (Mouse.current.rightButton.wasPressedThisFrame)
        {
            ActiveSlot = PortalSlot.Orange;
        }

        if (Mouse.current.leftButton.wasReleasedThisFrame)
        {
            TryPlaceWithFeedback(PortalSlot.Blue);
        }

        if (Mouse.current.rightButton.wasReleasedThisFrame)
        {
            TryPlaceWithFeedback(PortalSlot.Orange);
        }
    }

    private void TryPlaceWithFeedback(PortalSlot slot)
    {
        PortalPlacementCheck result = TryPlace(slot);
        PlacementAttempted?.Invoke(result.Failure);
        AudioClip clip = result.IsValid ? placementSuccessClip : placementFailureClip;
        SoundFXManager soundManager = SoundFXManager.instance;

        if (clip != null && soundManager != null)
        {
            soundManager.PlaySoundFXClip(clip, transform, 1f);
        }
    }

    public PortalPlacementCheck TryPlace(PortalSlot slot)
    {
        if (!CanPlacePortals)
        {
            return PortalPlacementCheck.Invalid(default, PortalPlacementFailure.InputBlocked);
        }

        if (placementService == null || !TryGetAimHit(out RaycastHit hit))
        {
            return PortalPlacementCheck.Invalid(default, PortalPlacementFailure.MissingSurface);
        }

        return placementService.TryPlace(slot, hit, IsOutOfRange(hit));
    }

    public bool TryRemoveAimedPortal()
    {
        if (!allowRemoval || !CanPlacePortals || playerCamera == null || placementService == null)
        {
            return false;
        }

        RaycastHit[] hits = Physics.RaycastAll(
            GetAimRay(), AimRayLength, raycastMask, QueryTriggerInteraction.Collide);
        Array.Sort(hits, static (first, second) => first.distance.CompareTo(second.distance));

        foreach (RaycastHit hit in hits)
        {
            PortalEndpoint portal = hit.collider.GetComponentInParent<PortalEndpoint>();
            if (portal != null)
            {
                return !IsOutOfRange(hit) && placementService.TryRemove(portal);
            }

            if (!hit.collider.isTrigger)
            {
                return false;
            }
        }

        return false;
    }

    public bool IsOutOfRange(RaycastHit hit)
    {
        return aimDistance > maxDistance &&
            (hit.point - playerCamera.transform.position).sqrMagnitude > maxDistance * maxDistance;
    }

    public bool TryGetAimHit(out RaycastHit hit)
    {
        hit = default;
        if (playerCamera == null)
        {
            return false;
        }

        return Physics.Raycast(
            GetAimRay(),
            out hit,
            AimRayLength,
            raycastMask,
            QueryTriggerInteraction.Ignore);
    }

    private Ray GetAimRay()
    {
        return playerCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
    }

    private void Reset()
    {
        playerCamera = GetComponentInChildren<Camera>();
        placementService = GetComponent<PortalPlacementService>();
    }

    private void OnValidate()
    {
        maxDistance = Mathf.Max(0.01f, maxDistance);
    }
}
