using System.Collections.Generic;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace WeightlessWayfare
{
    [CreateAssetMenu(fileName = "lvl", menuName = "LevelDef")]
    public class LevelDef : ScriptableObject
    {
        public string cachedName
        {
            get { if (string.IsNullOrEmpty(_cachedName)) _cachedName = name; return _cachedName; }
            set { _cachedName = value; name = value; }
        }
        private string _cachedName;
        public string sceneName;

        public bool isInScene { get { return SceneManager.GetActiveScene().name == sceneName; } }

        public const string saveStarsKeyFormat = "{0}Stars";
        public int stars 
        { 
            get 
            { 
                return SaveManager.instance && SaveManager.instance.activeSaveData != null && SaveManager.instance.activeSaveData.levelToStars != null ? SaveManager.instance.activeSaveData.levelToStars.GetValueOrDefault(string.Format(saveStarsKeyFormat, cachedName)) : 0; 
            }
            set 
            {
                string key = string.Format(saveStarsKeyFormat, cachedName);
                if (SaveManager.instance.activeSaveData.levelToStars.ContainsKey(key))
                {
                    SaveManager.instance.activeSaveData.levelToStars[key] = value;
                }
                else
                {
                    SaveManager.instance.activeSaveData.levelToStars.Add(key, value);
                } 
            } 
        }
        public int threeStarMaxActions;
        public int twoStarMaxActions;

        public void LoadScene()
        {
            SceneManager.LoadScene(sceneName);
        }
#if UNITY_EDITOR
        public SceneAsset sceneAsset;

        [MenuItem("Assets/Create/LevelDef/From Scene", validate = true)]
        private static bool Validate()
        {
            return Selection.activeObject is SceneAsset;
        }
        [MenuItem("Assets/Create/LevelDef/From Scene")]
        private static void CreateFromScene()
        {
            LevelDef newObject = CreateInstance<LevelDef>();
            string selectedObjectPath = AssetDatabase.GetAssetPath(Selection.activeObject);
            string name = $"lvl{Selection.activeObject.name}";
            string path = AssetDatabase.GenerateUniqueAssetPath(selectedObjectPath.Substring(0, selectedObjectPath.LastIndexOf(Selection.activeObject.name)) + name +".asset");

            SceneAsset scene = (SceneAsset)Selection.activeObject;
            newObject.sceneAsset = scene;
            newObject.cachedName = name;
            newObject.sceneName = scene.name;

            AssetDatabase.CreateAsset(newObject, path);
            AssetDatabase.SaveAssets();
            Selection.activeObject = newObject;
        }
#endif
    }
}
