using System.Collections;
using UnityEngine;

namespace Door_Button
{
    /// <summary>
    /// Button activated by player interaction (see PlayerInteraction).
    /// Once active it stays active until Deactivate() is called (e.g. by ChainInputController).
    /// On activation the visual physically moves in and returns back.
    /// </summary>
    public class InteractButton : BaseInput, IInteractable
    {
        [Header("Press animation")]
        [SerializeField] private Transform movingPart;
        [SerializeField] private Vector3 pressDirection = Vector3.down;
        [SerializeField, Min(0f)] private float pressDepth = 0.05f;
        [SerializeField, Min(0.01f)] private float pressDuration = 0.1f;
        [SerializeField, Min(0.01f)] private float releaseDuration = 0.15f;

        private Vector3 restPosition;
        private Coroutine animation;

        protected override void Awake()
        {
            base.Awake();
            if (movingPart == null) movingPart = transform;
            restPosition = movingPart.localPosition;
        }

        public void Interact()
        {
            if (IsActive) return;

            SetActive(true);

            if (animation != null) StopCoroutine(animation);
            animation = StartCoroutine(PressRoutine());
        }

        public void Deactivate() => SetActive(false);

        private IEnumerator PressRoutine()
        {
            Vector3 pressed = restPosition + pressDirection.normalized * pressDepth;

            yield return Move(restPosition, pressed, pressDuration);
            yield return Move(pressed, restPosition, releaseDuration);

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
    }
}
