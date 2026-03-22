// _Source/SaveHandlers/JsonSaveService.cs
using _Source.Data;
using System.IO;
using UnityEngine;

namespace _Source.SaveHandlers
{
    public class JsonSaveService : ISaveService
    {
        private string defaultPath;
        private const string FILE_NAME = "game_data.json";

        public JsonSaveService()
        {
            defaultPath = Path.Combine(Application.persistentDataPath, FILE_NAME);
            Debug.Log($"{GetType().Name} | Save path: {defaultPath}");
        }

        public bool Save(GameData data, string path = null)
        {
            string savePath = string.IsNullOrEmpty(path) ? defaultPath : path;
            try
            {
                string json = JsonUtility.ToJson(data, true);
                File.WriteAllText(savePath, json);
                // Debug.Log($"{GetType().Name} | Saved: points={data.points}, playTime={data.playTime}");
                return true;
            }
            catch (System.Exception e)
            {
                Debug.LogError($"{GetType().Name} | Failed to save: {e.Message}");
                return false;
            }
        }

        public GameData Load(string path = null)
        {
            string loadPath = string.IsNullOrEmpty(path) ? defaultPath : path;
            try
            {
                if (File.Exists(loadPath))
                {
                    string json = File.ReadAllText(loadPath);
                    var data = JsonUtility.FromJson<GameData>(json);
                    // Debug.Log($"{GetType().Name} | Loaded: points={data.points}, playTime={data.playTime}");
                    return data;
                }
                else
                {
                    // Debug.Log($"{GetType().Name} | No save file found at {loadPath}, returning default.");
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"{GetType().Name} |Failed to load: {e.Message}");
            }
            return new GameData(0, 0);
        }

        public void Reset()
        {
            if (File.Exists(defaultPath))
            {
                File.Delete(defaultPath);
                // Debug.Log($"{GetType().Name} | Reset: deleted {defaultPath}");
            }
        }
    }
}