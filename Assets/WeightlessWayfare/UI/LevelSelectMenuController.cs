using System;
using UnityEngine;
using UnityEngine.UIElements;

namespace WeightlessWayfare
{
    [RequireComponent(typeof(UIDocument))]
    public class LevelSelectMenuController : MonoBehaviour
    {
        public LevelDef[] levels;

        private UIDocument document;
        private Button[] buttons;
        private Button resetSaveButton;
        private void Awake()
        {
            document = GetComponent<UIDocument>();
            for (int i = 0; i < Math.Min(buttons.Length, levels.Length); i++)
            {
                buttons[i] = document.rootVisualElement.Q<Button>($"Level{i + 1}Button");
            }
            resetSaveButton = document.rootVisualElement.Q<Button>("ResetSaveButton");
        }
        private void OnEnable()
        {
            for (int i = 0; i < Math.Min(buttons.Length, levels.Length); i++)
            {
                buttons[i].RegisterCallback<ClickEvent, int>(PressLevelButton, i);
            }
            resetSaveButton.RegisterCallback<ClickEvent>(ResetSaveButton);
            UpdateLevelStars();
        }
        private void PressLevelButton(ClickEvent clickEvent, int index)
        {
            levels[index].LoadScene();
        }
        private void ResetSaveButton(ClickEvent clickEvent)
        {
            SaveManager.instance.ResetSave();
            UpdateLevelStars();
        }
        private void UpdateLevelStars()
        {
            for (int i = 0; i < Math.Min(buttons.Length, levels.Length); i++)
            {
                for (int j = 1; j <= 3; j++)
                {
                    document.rootVisualElement.Q($"Level{i}Star{j}").style.display = levels[i].stars >= j ? DisplayStyle.Flex : DisplayStyle.None;
                }
            }
        }
        private void OnDisable()
        {
            for (int i = 0; i < Math.Min(buttons.Length, levels.Length); i++)
            {
                buttons[i].UnregisterCallback<ClickEvent, int>(PressLevelButton);
            }
            resetSaveButton.UnregisterCallback<ClickEvent>(ResetSaveButton);
        }
    }
}
