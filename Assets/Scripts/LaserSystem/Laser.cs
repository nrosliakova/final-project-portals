using UnityEngine;
using UnityEngine.InputSystem;

namespace LazerSystem
{
    [RequireComponent(typeof(LineRenderer))]
    public class Laser : MonoBehaviour
    {
        [SerializeField] private bool activeted = false;

        private LineRenderer lineRenderer;
        [SerializeField] private LaserRenderingSettings laserRenderingSettings;

        private Vector3 sourcePosition;
        const float distance = 1000f;

        private LaserSensor lastSensor;

        void Awake()
        {
            lineRenderer = GetComponent<LineRenderer>();
            laserRenderingSettings.Apply(lineRenderer);
        }

        void FixedUpdate()
        {
            if (!activeted)
            {
                lineRenderer.positionCount = 0;
                if (lastSensor != null)
                {
                     LaserSensor.HandleLaser(this, lastSensor, null);
                     lastSensor = null;
                }

                return;
            }

            sourcePosition = transform.position;
            CastBeam(sourcePosition, transform.forward);
        }

        private void CastBeam(Vector3 origin, Vector3 direction)
        {
            var ray = new Ray(origin, direction);
            lineRenderer.positionCount = 2;
            lineRenderer.SetPosition(0, origin);

            if (!Physics.Raycast(ray, out RaycastHit hit, distance))
            {
                var endPoint = origin + direction * distance;
                lineRenderer.SetPosition(1, endPoint);
                
                if (lastSensor != null)
                {
                    LaserSensor.HandleLaser(this, lastSensor, null);
                    lastSensor = null;
                }
                return;
            }

            lineRenderer.SetPosition(1, hit.point);

            var currentSensor = hit.collider.GetComponent<LaserSensor>();
            if (currentSensor != null && currentSensor != lastSensor)
            {
                LaserSensor.HandleLaser(this, lastSensor, currentSensor);
                lastSensor = currentSensor;
            }

            if (currentSensor == null && lastSensor != null)
            {
                LaserSensor.HandleLaser(this, lastSensor, null);
                lastSensor = null;
            }
        }
    }
}