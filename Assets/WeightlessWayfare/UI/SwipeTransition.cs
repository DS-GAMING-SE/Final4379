using DG.Tweening;
using System;
using System.Collections;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UIElements;

namespace WeightlessWayfare
{
    public class SwipeTransition : MonoBehaviour
    {
        private UIDocument document;
        [NonSerialized]
        public string sceneName;
        private const float FADE_HALF_TIME = 0.3f;
        private static SwipeTransition swipeTransition;
        private void Awake()
        {
            document = GetComponent<UIDocument>();
        }
        void Start()
        {
            document.rootVisualElement.DOMoveX(1000, FADE_HALF_TIME).From();
            StartCoroutine(LoadSceneAndEndTransition());
        }

        private IEnumerator LoadSceneAndEndTransition()
        {
            yield return new WaitForSeconds(FADE_HALF_TIME);
            SceneManager.LoadScene(sceneName);
            document.rootVisualElement.DOMoveX(-1000, FADE_HALF_TIME);
            yield return new WaitForSeconds(FADE_HALF_TIME);
            GameObject.Destroy(gameObject);
        }
        public static void SwipeTransitionToScene(string sceneName)
        {
            if (swipeTransition) return;

            swipeTransition = GameObject.Instantiate(Resources.Load<GameObject>("SwipeTransition")).GetComponent<SwipeTransition>();
            DontDestroyOnLoad(swipeTransition);
            swipeTransition.sceneName = sceneName;
        }
    }
}
