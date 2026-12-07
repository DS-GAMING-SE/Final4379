using System;
using Unity.VectorGraphics;
using UnityEngine;
using UnityEngine.UIElements;

namespace WeightlessWayfare
{
    [RequireComponent(typeof(UIDocument))]
    public class LevelSelectMenuController : MonoBehaviour
    {
        public LevelDef[] levels;

        private UIDocument document;
        private VisualElement[] buttonRoots;
        private Button[] buttons;
        private Button resetSaveButton;
        [SerializeField]
        private AudioClip buttonPressSound;
        private void Awake()
        {
            document = GetComponent<UIDocument>();
            buttonRoots = new VisualElement[levels.Length];
            buttons = new Button[levels.Length];
            for (int i = 0; i < levels.Length; i++)
            {
                buttonRoots[i] = document.rootVisualElement.Q($"Level{i + 1}ButtonVisualTree");
                Debug.Log("button root " + buttonRoots[i]);
                buttons[i] = buttonRoots[i].Q<Button>();
                Debug.Log("buttons " + buttons[i]);
            }
            resetSaveButton = document.rootVisualElement.Q<Button>("ResetSaveButton");
        }
        private void OnEnable()
        {
            for (int i = 0; i < levels.Length; i++)
            {
                buttons[i].RegisterCallback<ClickEvent, int>(PressLevelButton, i);
                //buttons[i].RegisterCallback<ClickEvent>(PressLevelButtonTest);
            }
            Debug.Log("Buttons found");
            resetSaveButton.RegisterCallback<ClickEvent>(ResetSaveButton);
            Debug.Log("Reset save button found");
            UpdateLevelStars();
        }
        private void PressLevelButtonTest(ClickEvent clickEvent)
        {
            if (buttonPressSound) SoundEffectManager.PlaySound(buttonPressSound, 1f, true);
        }
        private void PressLevelButton(ClickEvent clickEvent, int index)
        {
            SwipeTransition.SwipeTransitionToScene(levels[index].sceneName);
            if (buttonPressSound) SoundEffectManager.PlaySound(buttonPressSound, 1f, true);
        }
        private void ResetSaveButton(ClickEvent clickEvent)
        {
            SaveManager.instance.ResetSave();
            UpdateLevelStars();
            if (buttonPressSound) SoundEffectManager.PlaySound(buttonPressSound, 1f, true);
        }
        private void UpdateLevelStars()
        {
            for (int i = 0; i < levels.Length; i++)
            {
                for (int j = 1; j <= 3; j++)
                {
                    buttonRoots[i].Q($"Star{j}").style.visibility = levels[i].stars >= j ? Visibility.Visible : Visibility.Hidden;
                }
            }
        }
        private void OnDisable()
        {
            for (int i = 0; i < levels.Length; i++)
            {
                buttons[i].UnregisterCallback<ClickEvent, int>(PressLevelButton);
            }
            resetSaveButton.UnregisterCallback<ClickEvent>(ResetSaveButton);
        }
    }
}
