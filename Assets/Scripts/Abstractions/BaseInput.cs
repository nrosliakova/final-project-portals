using System;
using UnityEngine;

namespace Door_Button
{
    public abstract class BaseInput : MonoBehaviour, IInput
    {
        public Action<IInput, bool> OnInputChange;
        
        [SerializeField] private Renderer indicator;
        [SerializeField] private Color activeColor = Color.green;
        [SerializeField] private Color inactiveColor = Color.red;

        public bool IsActive { get; private set; }

        private MaterialPropertyBlock propertyBlock;

        protected virtual void Awake()
        {
            UpdateIndicator();
        }
        
        protected virtual void SetActive(bool active)
        {
            if (IsActive == active) return;

            IsActive = active;
            UpdateIndicator();
            OnInputChange?.Invoke(this, IsActive);
        }

        protected virtual void UpdateIndicator()
        {
            Color color = IsActive ? activeColor : inactiveColor;

            if (indicator != null)
            {
                propertyBlock ??= new MaterialPropertyBlock();
                indicator.GetPropertyBlock(propertyBlock);
                propertyBlock.SetColor("_BaseColor", color);
                indicator.SetPropertyBlock(propertyBlock);
            }
            
        }
    }
}