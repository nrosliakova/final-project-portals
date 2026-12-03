using UnityEngine;

namespace LazerSystem
{
    [CreateAssetMenu(menuName = "LazerSystem/Render Settings")]
    public class LaserRenderingSettings : ScriptableObject
    {
        [SerializeField] private Color color;
        [SerializeField] private float thickness;
        [SerializeField] [Range(1f, 200f)] private float emissionAmount;

        public void Apply(LineRenderer lineRenderer)
        {
            lineRenderer.material = new Material(Shader.Find("Universal Render Pipeline/Simple Lit"));
            lineRenderer.material.EnableKeyword("_EMISSION");
            lineRenderer.material.SetColor("_EmissionColor", color * emissionAmount);
            lineRenderer.startWidth = thickness;
            lineRenderer.startColor = color;
        }
    }
}