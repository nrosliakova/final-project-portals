using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace MVP
{
    public enum State
    {
        Playing = 0,
        Over = 1
    }
    public class GameMode : MonoBehaviour
    {
        [SerializeField] private PlayerGameplayControls playerControls;
        public State CurrentState { get; private set; } = State.Playing;

        public event Action<State> StateChanged;

        [SerializeField] private Transform completionZone;
        [SerializeField] private Vector3 halfExtents = Vector3.one;
        [SerializeField] private LayerMask playerLayer;
        [SerializeField] private string nextScenePath;
        [SerializeField] private bool restartFromFirstScene;

        private void FixedUpdate()
        {
            if (CurrentState == State.Playing)
                IsGameOver();
        }

        public bool IsGameOver()
        {
            if (CurrentState == State.Over)
                return true;

            if (Physics.CheckBox(
                    completionZone.position,
                    halfExtents,
                    completionZone.rotation,
                    playerLayer))
            {
                CurrentState = State.Over;
                playerControls.DisableGameplay();
                
                StateChanged?.Invoke(CurrentState);
            }

            return CurrentState == State.Over;
        }

        public void ReloadGame()
        {
            int restartSceneIndex = restartFromFirstScene ? 0 : SceneManager.GetActiveScene().buildIndex;
            SceneManager.LoadScene(restartSceneIndex);
        }

        public void LoadNextLevel()
        {
            if (CurrentState != State.Over || string.IsNullOrEmpty(nextScenePath))
            {
                return;
            }

            string sceneAssetPath = nextScenePath.EndsWith(".unity", StringComparison.OrdinalIgnoreCase)
                ? nextScenePath
                : nextScenePath + ".unity";
            int nextSceneIndex = SceneUtility.GetBuildIndexByScenePath(sceneAssetPath);
            if (nextSceneIndex < 0)
            {
                Debug.LogError($"Next level '{sceneAssetPath}' is missing from the active build scene list.", this);
                return;
            }

            SceneManager.LoadScene(nextSceneIndex);
        }
    }
}
