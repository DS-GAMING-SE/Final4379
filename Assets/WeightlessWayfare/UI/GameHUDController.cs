using DG.Tweening;
using System.Collections;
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
        [SerializeField]
        private VisualElement[] stars;
        [SerializeField]
        private AudioClip starSound;
        private float alpha;
        private void Awake()
        {
            document = GetComponent<UIDocument>();
            HUDVisualTree = document.rootVisualElement;//.Q("HUDVisualTree");
            exitButton = HUDVisualTree.Q<Button>("ExitButton");
            retryButton = HUDVisualTree.Q<Button>("RetryButton");
            levelEndVisualTree = HUDVisualTree.Q("LevelEndVisualTree");
            stars = new VisualElement[3];
            for (int i = 0; i < stars.Length; i++)
            {
                stars[i] = HUDVisualTree.Q("Star" + (i + 1));
            }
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
        public void ShowLevelEndUI(int stars)
        {
            levelEndVisualTree.style.display = DisplayStyle.Flex;
            goToSceneOnTouch.enabled = true;
            // I hate ui toolkit
            alpha = 0f;
            DOTween.To(() => alpha, x => { alpha = x; levelEndVisualTree.style.opacity = alpha; }, 1f, 0.3f);
            UpdateLevelStars(0);
            StartCoroutine(AddStarAfterDelay(0.4f, 0, stars));
        }
        private IEnumerator AddStarAfterDelay(float delay, int index, int numStars)
        {
            yield return new WaitForSeconds(delay);
            UpdateLevelStar(index, numStars >= index + 1);
            index++;
            if (index < 3) StartCoroutine(AddStarAfterDelay(0.17f, index, numStars));
        }
        private void UpdateLevelStars(int numStars)
        {
            for (int i = 1; i <= 3; i++)
            {
                UpdateLevelStar(i - 1, numStars >= i);
            }
        }
        private void UpdateLevelStar(int star, bool show)
        {
            stars[star].style.visibility = show ? Visibility.Visible : Visibility.Hidden;
            if (show)
            {
                stars[star].style.scale = Vector3.one * 2f;
                stars[star].DOScale(1f, 0.12f);
                if (starSound) SoundEffectManager.PlaySound(starSound);
            }
        }
    }
}
