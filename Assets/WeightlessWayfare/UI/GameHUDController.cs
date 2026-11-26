using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace WeightlessWayfare
{
    public class GameHUDController : MonoBehaviour
    {
        [SerializeField] private GameController gameController;

        private UIDocument document;
        private VisualElement HUDVisualTree;
        private Button exitButton;
        private Button retryButton;
        [SerializeField]
        private string exitSceneName = "LevelSelect";

        private void Awake()
        {
            document = GetComponent<UIDocument>();
            HUDVisualTree = document.rootVisualElement;//.Q("HUDVisualTree");
            exitButton = HUDVisualTree.Q<Button>("ExitButton");
            retryButton = HUDVisualTree.Q<Button>("RetryButton");
        }
        private void OnEnable()
        {
            exitButton.RegisterCallback<ClickEvent>(ExitButtonPressed);
            retryButton.RegisterCallback<ClickEvent>(RetryButtonPressed);
        }
        private void OnDisable()
        {
            exitButton.UnregisterCallback<ClickEvent>(ExitButtonPressed);
            retryButton.UnregisterCallback<ClickEvent>(RetryButtonPressed);
        }
        private void ExitButtonPressed(ClickEvent clickEvent)
        {
            SceneManager.LoadScene(exitSceneName);
        }
        private void RetryButtonPressed(ClickEvent clickEvent)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
        }
    }
}
