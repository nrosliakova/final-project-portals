using System.Collections.Generic;
using UnityEngine;

namespace Door_Button
{
    /// <summary>
    /// Inputs must be activated in list order. Activating an input while any earlier
    /// one is inactive resets the whole chain. Active only when every input is active.
    /// </summary>
    public class ChainInputController : BaseInput
    {
        [SerializeField] private List<InteractButton> inputs = new();

        private bool resetting;

        protected override void Awake()
        {
            base.Awake();
            foreach (InteractButton input in inputs)
                if (input != null) input.OnInputChange += OnInputChanged;
        }

        private void OnInputChanged(IInput input, bool active)
        {
            if (resetting || !active) return;

            int index = inputs.IndexOf(input as InteractButton);
            if (index < 0) return;

            for (int i = 0; i < index; i++)
            {
                if (!inputs[i].IsActive)
                {
                    ResetChain();
                    return;
                }
            }

            SetActive(inputs.TrueForAll(i => i.IsActive));
        }

        private void ResetChain()
        {
            resetting = true;
            foreach (InteractButton input in inputs) input.Deactivate();
            resetting = false;
            SetActive(false);
        }
    }
}
