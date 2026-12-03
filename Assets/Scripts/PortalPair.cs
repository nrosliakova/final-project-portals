using UnityEngine;

public enum PortalDirection
{
    BothWays,
    BlueToOrange,
    OrangeToBlue
}

public class PortalPair : MonoBehaviour
{
    [SerializeField] private PortalEndpoint bluePortal;
    [SerializeField] private PortalEndpoint orangePortal;
    [SerializeField] private PortalDirection direction;

    public PortalEndpoint BluePortal => bluePortal;
    public PortalEndpoint OrangePortal => orangePortal;

    private void Awake()
    {
        SetPortals(bluePortal, orangePortal);
    }

    public void SetPortals(PortalEndpoint blue, PortalEndpoint orange)
    {
        if (bluePortal != null && bluePortal.Pair == this)
        {
            bluePortal.Pair = null;
        }

        if (orangePortal != null && orangePortal.Pair == this)
        {
            orangePortal.Pair = null;
        }

        bluePortal = blue;
        orangePortal = orange;

        if (bluePortal != null)
        {
            bluePortal.Pair = this;
        }

        if (orangePortal != null)
        {
            orangePortal.Pair = this;
        }
    }

    internal PortalEndpoint GetDestination(PortalEndpoint source)
    {
        bool fromBlue = source != null && source == bluePortal;
        bool fromOrange = source != null && source == orangePortal;
        if (!isActiveAndEnabled || (!fromBlue && !fromOrange) ||
            (fromBlue && direction == PortalDirection.OrangeToBlue) ||
            (fromOrange && direction == PortalDirection.BlueToOrange))
        {
            return null;
        }

        PortalEndpoint destination = fromBlue ? orangePortal : bluePortal;
        return destination != null && destination != source && destination.Pair == this &&
            destination.isActiveAndEnabled ? destination : null;
    }
}
