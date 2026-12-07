using System;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace MVP
{
    public class GameView : MonoBehaviour
    {
        [SerializeField] private GameObject goalHUD;
        [SerializeField] private GameObject endScreen;
        [SerializeField] private Button restartButton;
        [SerializeField] private PortalPlacementService placementService;
        [SerializeField] private TMP_Text placementBudgetText;

        public event Action RestartRequested;

        private void OnEnable()
        {
            restartButton.onClick.AddListener(OnRestartClicked);
            if (placementService != null && placementBudgetText != null)
            {
                placementService.PlacementsChanged += UpdatePlacementBudget;
            }
        }

        private void OnDisable()
        {
            restartButton.onClick.RemoveListener(OnRestartClicked);
            if (placementService != null)
            {
                placementService.PlacementsChanged -= UpdatePlacementBudget;
            }
        }

        private void Start()
        {
            UpdatePlacementBudget();
        }

        private void UpdatePlacementBudget()
        {
            if (placementService != null && placementBudgetText != null)
            {
                placementBudgetText.text =
                    $"PLACEMENTS  {placementService.RemainingPlacements} / {placementService.MaxPlacements}";
            }
        }

        public void ShowGoal()
        {
            goalHUD.SetActive(true);
            endScreen.SetActive(false);
        }

        public void ShowEndScreen()
        {
            goalHUD.SetActive(false);
            endScreen.SetActive(true);
        }

        public void OnRestartClicked()
        {
            RestartRequested?.Invoke();
        }
    }
}
