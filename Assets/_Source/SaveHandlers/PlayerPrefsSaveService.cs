// _Source/SaveHandlers/PlayerPrefsSaveService.cs
using _Source.Data;
using UnityEngine;

namespace _Source.SaveHandlers
{
    public class PlayerPrefsSaveService : ISaveService
    {
        private const string PLAYER_PREFS_KEY = "GameData";
        
        public bool Save(GameData data, string path = null)
        {
            try
            {
                string json = JsonUtility.ToJson(data);
                PlayerPrefs.SetString(PLAYER_PREFS_KEY, json);
                PlayerPrefs.Save();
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
            try
            {
                if (PlayerPrefs.HasKey(PLAYER_PREFS_KEY))
                {
                    string json = PlayerPrefs.GetString(PLAYER_PREFS_KEY);
                    var data = JsonUtility.FromJson<GameData>(json);
                    // Debug.Log($"{GetType().Name} | Loaded: points={data.points}, playTime={data.playTime}");
                    return data;
                }
                else
                {
                    // Debug.Log($"{GetType().Name} | No saved data found, returning default.");
                }
            }
            catch (System.Exception e)
            {
                Debug.LogError($"{GetType().Name} | Failed to load: {e.Message}");
            }
            return new GameData(0, 0);
        }

        public void Reset()
        {
            PlayerPrefs.DeleteKey(PLAYER_PREFS_KEY);
            PlayerPrefs.Save();
            // Debug.Log($"{GetType().Name} | Reset");
        }
    }
}