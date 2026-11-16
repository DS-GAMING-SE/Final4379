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
        public int stars { get { return PlayerPrefs.GetInt(string.Format(saveStarsKeyFormat, sceneName)); }
            set { PlayerPrefs.SetInt(string.Format(saveStarsKeyFormat, sceneName), value); } }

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
        static void CreateFromEntityState()
        {
            LevelDef newObject = CreateInstance<LevelDef>();
            string selectedObjectPath = AssetDatabase.GetAssetPath(Selection.activeObject);
            string path = AssetDatabase.GenerateUniqueAssetPath("lvl" + selectedObjectPath.Substring(0, selectedObjectPath.LastIndexOf(".")) + ".asset");

            SceneAsset scene = (SceneAsset)Selection.activeObject;
            newObject.sceneAsset = scene;

            AssetDatabase.CreateAsset(newObject, path);
            AssetDatabase.SaveAssets();
            Selection.activeObject = newObject;
        }
#endif
    }
}
