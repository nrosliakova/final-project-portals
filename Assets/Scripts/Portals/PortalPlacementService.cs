using System;
using System.Collections.Generic;
using UnityEngine;

public enum PortalSlot
{
    Blue,
    Orange
}

public enum PortalPlacementFailure
{
    None,
    MissingPair,
    MissingPortal,
    MissingFootprint,
    MissingSurface,
    SurfaceOccupied,
    SurfaceTooSmall,
    PortalAreaBlocked,
    ExitAreaBlocked,
    InputBlocked,
    RestrictedArea,
    OutOfRange,
    NoPlacementsRemaining
}

public readonly struct PortalPlacementCheck
{
    public bool IsValid { get; }
    public Pose Pose { get; }
    public PortalPlacementFailure Failure { get; }

    private PortalPlacementCheck(bool isValid, Pose pose, PortalPlacementFailure failure)
    {
        IsValid = isValid;
        Pose = pose;
        Failure = failure;
    }

    public static PortalPlacementCheck Valid(Pose pose)
    {
        return new PortalPlacementCheck(true, pose, PortalPlacementFailure.None);
    }

    public static PortalPlacementCheck Invalid(Pose pose, PortalPlacementFailure failure)
    {
        return new PortalPlacementCheck(false, pose, failure);
    }
}

[DisallowMultipleComponent]
public sealed class PortalPlacementService : MonoBehaviour
{
    [Header("Controlled pair")]
    [SerializeField] private PortalPair controlledPair;
    [SerializeField] private PortalPlacementSurface initialBlueSurface;
    [SerializeField] private PortalPlacementSurface initialOrangeSurface;

    [Header("Validation")]
    [SerializeField] private Material portalableWallMaterial;
    [SerializeField] private LayerMask blockingLayers = ~0;
    [SerializeField] private LayerMask restrictedLayers;
    [SerializeField] private float exitRadius = 0.5f;
    [SerializeField] private float exitHeight = 2f;
    [SerializeField] private float exitMargin = 0.05f;

    [Header("Room placement limit")]
    [SerializeField] private bool usePlacementLimit;
    [SerializeField, Min(0)] private int maxPlacements = 2;

    private readonly Dictionary<PortalPlacementSurface, PortalEndpoint> occupiedSurfaces =
        new Dictionary<PortalPlacementSurface, PortalEndpoint>();
    private readonly Dictionary<PortalEndpoint, PortalPlacementSurface> portalSurfaces =
        new Dictionary<PortalEndpoint, PortalPlacementSurface>();
    private readonly Dictionary<MeshCollider, PortalWallGeometry> wallGeometries =
        new Dictionary<MeshCollider, PortalWallGeometry>();

    private Pose initialBluePose;
    private Pose initialOrangePose;
    private bool initialBlueActive;
    private bool initialOrangeActive;
    private bool initialized;

    public PortalPair ControlledPair => controlledPair;
    public int MaxPlacements => maxPlacements;
    public int RemainingPlacements { get; private set; }
    public event Action PlacementsChanged;
    public event Action PortalRemoved;

    private void Awake()
    {
        RemainingPlacements = maxPlacements;
        Initialize();
    }

    public void Initialize()
    {
        if (initialized || controlledPair == null)
        {
            return;
        }

        PortalEndpoint blue = controlledPair.BluePortal;
        PortalEndpoint orange = controlledPair.OrangePortal;
        if (blue == null || orange == null)
        {
            return;
        }

        initialBluePose = new Pose(blue.transform.position, blue.transform.rotation);
        initialOrangePose = new Pose(orange.transform.position, orange.transform.rotation);
        initialBlueActive = blue.gameObject.activeSelf;
        initialOrangeActive = orange.gameObject.activeSelf;
        RegisterInitialSurface(blue, initialBlueSurface);
        RegisterInitialSurface(orange, initialOrangeSurface);
        initialized = true;
    }

    public PortalPlacementCheck CheckPlacement(PortalSlot slot, PortalPlacementSurface surface)
    {
        Pose pose = surface != null ? surface.GetPlacementPose() : default;
        return CheckPlacement(slot, pose, surface, default);
    }

    public PortalPlacementCheck CheckPlacement(PortalSlot slot, RaycastHit hit, bool outOfRange = false)
    {
        return CheckPlacement(slot, hit, outOfRange, out _);
    }

    private PortalPlacementCheck CheckPlacement(
        PortalSlot slot, RaycastHit hit, bool outOfRange, out PortalPlacementSurface surface)
    {
        Collider collider = hit.collider;
        surface = collider != null ? collider.GetComponentInParent<PortalPlacementSurface>() : null;
        if (collider == null)
        {
            return PortalPlacementCheck.Invalid(default, PortalPlacementFailure.MissingSurface);
        }

        Vector3 up = Mathf.Abs(Vector3.Dot(hit.normal, Vector3.up)) > 0.99f
            ? Vector3.forward
            : Vector3.up;
        Pose pose = surface != null
            ? surface.GetPlacementPose()
            : new Pose(hit.point + hit.normal * 0.03f, Quaternion.LookRotation(hit.normal, up));
        return CheckPlacement(slot, pose, surface, hit, outOfRange);
    }

    private PortalPlacementCheck CheckPlacement(
        PortalSlot slot, Pose pose, PortalPlacementSurface surface, RaycastHit hit, bool outOfRange = false)
    {
        Initialize();

        if (controlledPair == null)
        {
            return PortalPlacementCheck.Invalid(pose, PortalPlacementFailure.MissingPair);
        }

        PortalEndpoint portal = GetPortal(slot);
        if (portal == null)
        {
            return PortalPlacementCheck.Invalid(pose, PortalPlacementFailure.MissingPortal);
        }

        PortalWallGeometry wall = null;
        if (surface == null && !TryGetWall(hit, out wall))
        {
            return PortalPlacementCheck.Invalid(pose, PortalPlacementFailure.MissingSurface);
        }

        if (outOfRange)
        {
            return PortalPlacementCheck.Invalid(pose, PortalPlacementFailure.OutOfRange);
        }

        if (usePlacementLimit && RemainingPlacements == 0)
        {
            return PortalPlacementCheck.Invalid(pose, PortalPlacementFailure.NoPlacementsRemaining);
        }

        if (surface != null && occupiedSurfaces.TryGetValue(surface, out PortalEndpoint occupant) &&
            occupant != portal)
        {
            return PortalPlacementCheck.Invalid(pose, PortalPlacementFailure.SurfaceOccupied);
        }

        PortalPlacementFootprint footprint = portal.GetComponent<PortalPlacementFootprint>();
        if (footprint == null)
        {
            return PortalPlacementCheck.Invalid(pose, PortalPlacementFailure.MissingFootprint);
        }

        Vector2 requiredSize = footprint.Size;
        bool fits = surface != null
            ? surface.AvailableSize.x >= requiredSize.x && surface.AvailableSize.y >= requiredSize.y
            : wall.Fits(hit, pose.rotation, requiredSize);
        if (!fits)
        {
            return PortalPlacementCheck.Invalid(pose, PortalPlacementFailure.SurfaceTooSmall);
        }

        if (!IsPlacementRayClear(pose))
        {
            return PortalPlacementCheck.Invalid(pose, PortalPlacementFailure.RestrictedArea);
        }

        if (HasBlockingPortalOverlap(portal, footprint, surface, pose))
        {
            return PortalPlacementCheck.Invalid(pose, PortalPlacementFailure.PortalAreaBlocked);
        }

        if (HasBlockingExitOverlap(portal, footprint, surface, pose))
        {
            return PortalPlacementCheck.Invalid(pose, PortalPlacementFailure.ExitAreaBlocked);
        }

        return PortalPlacementCheck.Valid(pose);
    }

    public PortalPlacementCheck TryPlace(PortalSlot slot, PortalPlacementSurface surface)
    {
        return ApplyPlacement(slot, surface, CheckPlacement(slot, surface));
    }

    public PortalPlacementCheck TryPlace(PortalSlot slot, RaycastHit hit, bool outOfRange = false)
    {
        PortalPlacementCheck check = CheckPlacement(slot, hit, outOfRange, out PortalPlacementSurface surface);
        return ApplyPlacement(slot, surface, check);
    }

    private PortalPlacementCheck ApplyPlacement(
        PortalSlot slot, PortalPlacementSurface surface, PortalPlacementCheck check)
    {
        if (!check.IsValid)
        {
            return check;
        }

        PortalEndpoint portal = GetPortal(slot);
        if (portalSurfaces.TryGetValue(portal, out PortalPlacementSurface oldSurface) &&
            oldSurface != null && oldSurface != surface)
        {
            occupiedSurfaces.Remove(oldSurface);
        }

        portal.transform.SetPositionAndRotation(check.Pose.position, check.Pose.rotation);
        if (surface != null)
        {
            portalSurfaces[portal] = surface;
            occupiedSurfaces[surface] = portal;
        }
        else
        {
            portalSurfaces.Remove(portal);
        }
        portal.gameObject.SetActive(true);
        Physics.SyncTransforms();
        if (usePlacementLimit)
        {
            RemainingPlacements--;
            PlacementsChanged?.Invoke();
        }

        return check;
    }

    public void ResetPlacement()
    {
        Initialize();
        if (!initialized)
        {
            return;
        }

        PortalEndpoint blue = controlledPair.BluePortal;
        PortalEndpoint orange = controlledPair.OrangePortal;
        blue.transform.SetPositionAndRotation(initialBluePose.position, initialBluePose.rotation);
        orange.transform.SetPositionAndRotation(initialOrangePose.position, initialOrangePose.rotation);
        blue.gameObject.SetActive(initialBlueActive);
        orange.gameObject.SetActive(initialOrangeActive);

        occupiedSurfaces.Clear();
        portalSurfaces.Clear();
        RegisterInitialSurface(blue, initialBlueSurface);
        RegisterInitialSurface(orange, initialOrangeSurface);
        Physics.SyncTransforms();
    }

    public bool TryRemove(PortalEndpoint portal)
    {
        Initialize();
        if (controlledPair == null || portal == null || !portal.isActiveAndEnabled ||
            (portal != controlledPair.BluePortal && portal != controlledPair.OrangePortal))
        {
            return false;
        }

        if (portalSurfaces.TryGetValue(portal, out PortalPlacementSurface surface) && surface != null)
        {
            occupiedSurfaces.Remove(surface);
        }

        portalSurfaces.Remove(portal);
        portal.gameObject.SetActive(false);
        Physics.SyncTransforms();
        PortalRemoved?.Invoke();
        return true;
    }

    public PortalEndpoint GetPortal(PortalSlot slot)
    {
        if (controlledPair == null)
        {
            return null;
        }

        return slot == PortalSlot.Blue ? controlledPair.BluePortal : controlledPair.OrangePortal;
    }

    public PortalEndpoint GetOccupant(PortalPlacementSurface surface)
    {
        return surface != null && occupiedSurfaces.TryGetValue(surface, out PortalEndpoint occupant)
            ? occupant
            : null;
    }

    private void RegisterInitialSurface(PortalEndpoint portal, PortalPlacementSurface surface)
    {
        if (portal == null || surface == null)
        {
            return;
        }

        if (occupiedSurfaces.TryGetValue(surface, out PortalEndpoint occupant) && occupant != portal)
        {
            Debug.LogWarning($"Placement surface {surface.name} is assigned to more than one portal.", this);
            return;
        }

        occupiedSurfaces[surface] = portal;
        portalSurfaces[portal] = surface;
    }

    private bool IsPlacementRayClear(Pose pose)
    {
        Camera cam = Camera.main;
        if (restrictedLayers.value == 0 || cam == null)
        {
            return true;
        }

        return !Physics.Linecast(
            cam.transform.position,
            pose.position,
            restrictedLayers,
            QueryTriggerInteraction.Collide);
    }

    private bool HasBlockingPortalOverlap(
        PortalEndpoint portal,
        PortalPlacementFootprint footprint,
        PortalPlacementSurface surface,
        Pose pose)
    {
        Vector2 size = footprint.Size;
        float depth = footprint.Depth;
        Vector3 center = pose.position + pose.rotation * Vector3.forward * (depth * 0.5f);
        Vector3 halfExtents = new Vector3(size.x * 0.5f, size.y * 0.5f, depth * 0.5f);
        Collider[] overlaps = Physics.OverlapBox(
            center,
            halfExtents,
            pose.rotation,
            blockingLayers,
            QueryTriggerInteraction.Collide);

        return ContainsBlockingCollider(overlaps, portal, surface);
    }

    private bool HasBlockingExitOverlap(
        PortalEndpoint portal,
        PortalPlacementFootprint footprint,
        PortalPlacementSurface surface,
        Pose pose)
    {
        float radius = Mathf.Max(0.01f, exitRadius);
        float height = Mathf.Max(radius * 2f, exitHeight);
        Vector3 forward = pose.rotation * Vector3.forward;
        Vector3 center = pose.position + forward *
            (footprint.Depth + radius + exitMargin);
        float segment = Mathf.Max(0f, height * 0.5f - radius);
        Vector3 point0 = center + Vector3.up * segment;
        Vector3 point1 = center - Vector3.up * segment;
        Collider[] overlaps = Physics.OverlapCapsule(
            point0,
            point1,
            radius,
            blockingLayers,
            QueryTriggerInteraction.Ignore);

        return ContainsBlockingCollider(overlaps, portal, surface);
    }

    private static bool ContainsBlockingCollider(
        Collider[] overlaps,
        PortalEndpoint movingPortal,
        PortalPlacementSurface targetSurface)
    {
        foreach (Collider candidate in overlaps)
        {
            if (candidate == null || (targetSurface != null && targetSurface.OwnsCollider(candidate)))
            {
                continue;
            }

            PortalEndpoint candidatePortal = candidate.GetComponentInParent<PortalEndpoint>();
            if (candidatePortal == movingPortal)
            {
                continue;
            }

            if (candidatePortal != null)
            {
                return true;
            }

            if (candidate.isTrigger)
            {
                continue;
            }

            return true;
        }

        return false;
    }

    private bool TryGetWall(RaycastHit hit, out PortalWallGeometry wall)
    {
        wall = null;
        if (portalableWallMaterial == null || Mathf.Abs(hit.normal.y) > 0.01f ||
            !(hit.collider is MeshCollider collider) || collider.sharedMesh == null)
        {
            return false;
        }

        if (!wallGeometries.TryGetValue(collider, out wall) || wall.Mesh != collider.sharedMesh)
        {
            wall = new PortalWallGeometry(collider, portalableWallMaterial);
            wallGeometries[collider] = wall;
        }

        return wall.AllowsTriangle(hit.triangleIndex);
    }

    private void OnValidate()
    {
        exitRadius = Mathf.Max(0.01f, exitRadius);
        exitHeight = Mathf.Max(exitRadius * 2f, exitHeight);
        exitMargin = Mathf.Max(0f, exitMargin);
    }
}
