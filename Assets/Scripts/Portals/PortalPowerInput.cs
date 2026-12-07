using System.Collections.Generic;
using Door_Button;
using UnityEngine;

[DisallowMultipleComponent]
public sealed class PortalPowerInput : MonoBehaviour, IActivatable
{
    [SerializeField] private PortalPair pair;
    [SerializeField] private Renderer[] portalRenderers;
    [SerializeField] private Material unpoweredMaterial;
    
    [SerializeField] private BaseInput input;

    private Material[] poweredMaterials;

    private void Awake()
    {
        input.OnInputChange += OnInputChanged;
        poweredMaterials = new Material[portalRenderers.Length];
        for (int i = 0; i < portalRenderers.Length; i++)
        {
            poweredMaterials[i] = portalRenderers[i].sharedMaterial;
        }

        SetActive(false);
    }

    public void OnInputChanged(IInput input, bool active) => SetActive(active);

    private void SetActive(bool active)
    {
        pair.enabled = active;
        if (poweredMaterials == null)
        {
            return;
        }

        for (int i = 0; i < portalRenderers.Length; i++)
        {
            portalRenderers[i].sharedMaterial = active ? poweredMaterials[i] : unpoweredMaterial;
        }
    }
}
