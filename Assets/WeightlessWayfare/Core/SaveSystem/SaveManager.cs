using UnityEngine;

namespace WeightlessWayfare
{
    public class SaveManager : MonoBehaviour
    {
        #region Lazy Singleton
        private static SaveManager _instance;
        public static SaveManager instance
        {
            get
            {
                if (!_instance)
                {
                    _instance = FindAnyObjectByType<SaveManager>();
                    if (!_instance)
                    {
                        GameObject saveManager = new GameObject("SaveManager", typeof(SaveManager));
                        DontDestroyOnLoad(saveManager);
                    }
                }
                return _instance;
            }
        }
        #endregion
        public SaveData activeSaveData { get; private set; } = new SaveData();
        public void Save()
        {
            SaveSystem.SaveToFile(activeSaveData);
        }
        public void Load()
        {
            activeSaveData = SaveSystem.LoadSaveData();
        }
        public void ResetSave()
        {
            activeSaveData = SaveSystem.CreateNewSaveFile();
        }
    }
}
