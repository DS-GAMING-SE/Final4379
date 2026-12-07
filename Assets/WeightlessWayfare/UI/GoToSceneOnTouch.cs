using UnityEngine;
using UnityEngine.SceneManagement;

namespace WeightlessWayfare
{
    public class GoToSceneOnTouch : MonoBehaviour
    {
        [SerializeField]
        private InputHandler inputHandler;
        [SerializeField]
        private string sceneName;
        // Start is called once before the first execution of Update after the MonoBehaviour is created
        void OnEnable()
        {
            inputHandler.TouchStarted += GoToScene;
        }

        private void OnDisable()
        {
            inputHandler.TouchStarted -= GoToScene;
        }
        private void GoToScene(Vector2 position)
        {
            inputHandler.TouchStarted -= GoToScene;
            SwipeTransition.SwipeTransitionToScene(sceneName);
        }
    }
}