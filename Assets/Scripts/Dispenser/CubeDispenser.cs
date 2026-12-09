using System.Collections;
using UnityEngine;

namespace Door_Button
{
    /// <summary>
    /// Spawns a cube at spawnPoint when its button is pressed, then resets the button so it can be pressed again.
    /// Any previously spawned cube is destroyed first, so a lost cube can be recovered.
    /// </summary>
    public class CubeDispenser : MonoBehaviour, IActivatable
    {
        [SerializeField] private InteractButton input;
        [SerializeField] private Transform spawnPoint;
        [SerializeField] private PickupObject cubePrefab;
        [SerializeField, Min(0f)] private float delay = 0.2f;

        private PickupObject currentCube;

        private void Awake()
        {
            if (input != null) input.OnInputChange += OnInputChanged;
        }

        private void OnDestroy()
        {
            if (input != null) input.OnInputChange -= OnInputChanged;
        }

        public void OnInputChanged(IInput changedInput, bool active)
        {
            if (!active) return;

            Dispense();
            StartCoroutine(ResetInputAfterDelay());
        }

        private IEnumerator ResetInputAfterDelay()
        {
            yield return new WaitForSeconds(delay);
            input.Deactivate();
        }

        public void Dispense()
        {
            if (cubePrefab == null || spawnPoint == null) return;

            if (currentCube != null) Destroy(currentCube.gameObject);

            currentCube = Instantiate(cubePrefab, spawnPoint.position, spawnPoint.rotation);
        }
    }
}
