using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace WeightlessWayfare
{
    public class GameHUDController : MonoBehaviour
    {
        [SerializeField] private GameController gameController;
        [SerializeField] private GoToSceneOnTouch goToSceneOnTouch;

        private UIDocument document;
        private VisualElement HUDVisualTree;
        private Button exitButton;
        private Button retryButton;
        [SerializeField]
        private AudioClip buttonPressSound;
        [SerializeField]
        private string exitSceneName = "LevelSelect";
        [SerializeField]
        private VisualElement levelEndVisualTree;

        private void Awake()
        {
            document = GetComponent<UIDocument>();
            HUDVisualTree = document.rootVisualElement;//.Q("HUDVisualTree");
            exitButton = HUDVisualTree.Q<Button>("ExitButton");
            retryButton = HUDVisualTree.Q<Button>("RetryButton");
            levelEndVisualTree = HUDVisualTree.Q("LevelEndVisualTree");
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
            if (buttonPressSound) SoundEffectManager.PlaySound(buttonPressSound, 1f, true);
        }
        private void RetryButtonPressed(ClickEvent clickEvent)
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex);
            if (buttonPressSound) SoundEffectManager.PlaySound(buttonPressSound, 1f, true);
        }
        public void ShowLevelEndUI()
        {
            levelEndVisualTree.style.display = DisplayStyle.Flex;
            goToSceneOnTouch.enabled = true;
        }
    }
}
