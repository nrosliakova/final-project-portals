using TMPro;
using UnityEngine;

namespace Door_Button
{
    [DisallowMultipleComponent]
    public sealed class TimedDoorInput : BaseInput, IActivatable
    {
        [SerializeField] private TMP_Text countdown;
        [SerializeField, Min(0.1f)] private float duration = 5f;
        [SerializeField] private BaseInput input;

        private float remaining;
        private int displayedSeconds = -1;
        private bool pressed;

        protected override void Awake()
        {
            base.Awake();
            input.OnInputChange += OnInputChanged;
            UpdateCountdown();
        }

        public void OnInputChanged(IInput input, bool active)
        {
            if (active && !pressed)
            {
                remaining = duration;
                SetActive(true);
                UpdateCountdown();
            }

            pressed = active;
        }

        private void Update()
        {
            if (remaining <= 0f)
            {
                return;
            }

            remaining = Mathf.Max(0f, remaining - Time.deltaTime);
            if (remaining == 0f)
            {
                SetActive(false);
            }

            UpdateCountdown();
        }

        private void UpdateCountdown()
        {
            int seconds = Mathf.CeilToInt(remaining);
            if (seconds == displayedSeconds)
            {
                return;
            }

            displayedSeconds = seconds;
            countdown.text = seconds > 0 ? $"{seconds} s" : string.Empty;
        }
    }
}
