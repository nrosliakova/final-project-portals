using System.Collections.Generic;
using UnityEngine;

namespace Door_Button
{
    public class SlidingDoor : MonoBehaviour, IActivatable
    {
        [SerializeField] private Rigidbody left;
        [SerializeField] private Rigidbody right;
        [SerializeField] private MonoBehaviour[] inputObjects;
        [SerializeField] private float openDistance = 1.5f;
        [SerializeField] private float speed = 2f;

        private bool isOpen;
        private Vector3 leftClosed;
        private Vector3 rightClosed;
        
        private readonly Dictionary<IInput, bool> inputStates = new();
        private bool hasInvalidInput;

        private void Awake()
        {
            leftClosed = left.transform.localPosition;
            rightClosed = right.transform.localPosition;
            
            if (inputObjects != null && inputObjects.Length > 0)
            {
                foreach (MonoBehaviour obj in inputObjects)
                {
                    if (obj is BaseInput input)
                    {
                        inputStates[input] = input.IsActive;
                        input.OnInputChange += OnInputChanged;
                    }
                    else
                        hasInvalidInput = true;
                }
            }

            RefreshState();
        }

        public void OnInputChanged(IInput input, bool isActive)
        {
            if (input == null || !inputStates.ContainsKey(input)) return;

            inputStates[input] = isActive;
            RefreshState();
        }
        
        private void RefreshState()
        {
            isOpen = !hasInvalidInput && inputStates.Count > 0;

            if (isOpen)
                foreach (bool active in inputStates.Values)
                    if (!active)
                    {
                        isOpen = false;
                        break;
                    }
        }

        private void FixedUpdate()
        {
            Move(left, leftClosed + Vector3.left * (isOpen ? openDistance : 0));
            Move(right, rightClosed + Vector3.right * (isOpen ? openDistance : 0));
        }

        private void Move(Rigidbody body, Vector3 localTarget)
        {
            Vector3 target = transform.TransformPoint(localTarget);
            Vector3 next = Vector3.MoveTowards(
                body.position, target, speed * Time.fixedDeltaTime);

            body.MovePosition(next);
        }
    }
}