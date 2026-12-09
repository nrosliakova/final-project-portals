using System.Collections;
using UnityEngine;

namespace Door_Button
{
    /// <summary>
    /// Catapults the player along the pad's forward direction plus upwards.
    /// Needs a trigger collider.
    /// </summary>
    [RequireComponent(typeof(Collider))]
    public class LaunchPad : MonoBehaviour
    {
        [SerializeField, Min(0f)] private float horizontalSpeed = 8f;
        [SerializeField, Min(0f)] private float upwardSpeed = 10f;
        [SerializeField, Min(0f)] private float cooldown = 0.5f;

        [Header("Visual")]
        [SerializeField] private Transform movingPart;
        [SerializeField] private Vector3 riseDirection = Vector3.up;
        [SerializeField, Min(0f)] private float riseDistance = 0.3f;
        [SerializeField, Min(0.01f)] private float riseDuration = 0.08f;
        [SerializeField, Min(0.01f)] private float returnDuration = 0.4f;

        private float nextLaunchTime;
        private Vector3 restPosition;
        private Coroutine animation;

        private void Awake()
        {
            if (movingPart != null) restPosition = movingPart.localPosition;
        }

        private void Reset()
        {
            GetComponent<Collider>().isTrigger = true;
        }

        private void OnTriggerEnter(Collider other)
        {
            if (Time.time < nextLaunchTime) return;
            if (!other.TryGetComponent(out PlayerMovement player)) return;

            Vector3 flat = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
            player.Launch(flat * horizontalSpeed + Vector3.up * upwardSpeed);
            nextLaunchTime = Time.time + cooldown;

            if (movingPart != null)
            {
                if (animation != null) StopCoroutine(animation);
                animation = StartCoroutine(RiseRoutine());
            }
        }

        private IEnumerator RiseRoutine()
        {
            Vector3 raised = restPosition + riseDirection.normalized * riseDistance;

            yield return Move(movingPart.localPosition, raised, riseDuration);
            yield return Move(raised, restPosition, returnDuration);

            animation = null;
        }

        private IEnumerator Move(Vector3 from, Vector3 to, float duration)
        {
            for (float t = 0f; t < 1f; t += Time.deltaTime / duration)
            {
                movingPart.localPosition = Vector3.Lerp(from, to, t);
                yield return null;
            }

            movingPart.localPosition = to;
        }

        private void OnDrawGizmosSelected()
        {
            Vector3 flat = Vector3.ProjectOnPlane(transform.forward, Vector3.up).normalized;
            Vector3 velocity = flat * horizontalSpeed + Vector3.up * upwardSpeed;

            Gizmos.color = Color.cyan;
            Vector3 position = transform.position;
            for (int i = 0; i < 30; i++)
            {
                float t = 0.05f;
                Vector3 next = position + velocity * t;
                Gizmos.DrawLine(position, next);
                position = next;
                velocity += Physics.gravity * t;
            }
        }
    }
}
