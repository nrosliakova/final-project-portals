using UnityEngine;

namespace LazerSystem
{
    [CreateAssetMenu(menuName = "LazerSystem/Render Settings")]
    public class LaserRenderingSettings : ScriptableObject
    {
        [SerializeField] private Material baseMaterial;
        [SerializeField] private Color color;
        [SerializeField] private float thickness;
        [SerializeField] [Range(1f, 200f)] private float emissionAmount;

        public void Apply(LineRenderer lineRenderer)
        {
            
            if (baseMaterial != null)
            {
                // Створюємо інстанс матеріалу з префаба-матеріалу — шейдер 100% потрапить у білд
                lineRenderer.material = new Material(baseMaterial);
            }
            
            if (lineRenderer.material != null)
            {
                lineRenderer.material.EnableKeyword("_EMISSION");
                lineRenderer.material.SetColor("_EmissionColor", color * emissionAmount);
            }
            
            lineRenderer.startWidth = thickness;
            lineRenderer.startColor = color;
        }
    }
}