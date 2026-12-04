using System.Collections.Generic;
using Door_Button;
using UnityEngine;
using UnityEngine.InputSystem;

public class CleanFieldController : MonoBehaviour, IActivatable
{
    [SerializeField] private GameObject field;
    private bool IsActivated = true;
    
    [SerializeField] private MonoBehaviour[] inputObjects;
    private readonly Dictionary<IInput, bool> inputStates = new();
    private bool hasInvalidInput;
    
    private void Awake()
    {
        if (inputObjects != null  && inputObjects.Length > 0)
        {
            foreach (MonoBehaviour obj in inputObjects)
            {
                if (obj is IInput input)
                    inputStates[input] = input.IsActive;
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
        IsActivated = !hasInvalidInput && inputStates.Count > 0;

        if (IsActivated)
            foreach (bool active in inputStates.Values)
                if (!active)
                {
                    IsActivated = false;
                    break;
                }
        
        if (field != null)
        {
            field.SetActive(IsActivated);
        }
    }
}
