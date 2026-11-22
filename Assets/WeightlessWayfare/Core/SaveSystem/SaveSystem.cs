using System.IO;
using UnityEngine;

namespace WeightlessWayfare
{
    public static class SaveSystem
    {
        public static readonly string SAVE_FOLDER = Application.persistentDataPath + "/";
        public static readonly string FILE_NAME = "save.json";


        public static void SaveToFile(SaveData levelSaveData)
        {
            File.WriteAllText(SAVE_FOLDER + FILE_NAME, JsonUtility.ToJson(levelSaveData));
        }

        public static SaveData LoadSaveData()
        {
            SaveData saveData = new SaveData();
            if (DoesSaveFileExist())
            {
                saveData = JsonUtility.FromJson<SaveData>(File.ReadAllText(SAVE_FOLDER + FILE_NAME));
            }
            else
            {
                saveData = CreateNewSaveFile();
            }
            return saveData;
        }
        public static SaveData CreateNewSaveFile()
        {
            SaveData saveData = new SaveData();
            SaveToFile(saveData);
            return saveData;
        }
        public static bool DoesSaveFileExist()
        {
            if (File.Exists(SAVE_FOLDER + FILE_NAME))
                return true;
            else
                return false;
        }
    }
}
