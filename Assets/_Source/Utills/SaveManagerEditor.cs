using _Source.Data;
using _Source.Managers;
using _Source.SaveHandlers;
using UnityEditor;
using UnityEngine;

namespace _Source.Utills
{
    [CustomEditor(typeof(SaveManager))]
    public class SaveManagerEditor : Editor
    {
#if UNITY_EDITOR

        public override void OnInspectorGUI()
        {
            DrawDefaultInspector();

            SaveManager manager = (SaveManager)target;

            EditorGUILayout.Space();
            EditorGUILayout.LabelField("Save Tools", EditorStyles.boldLabel);

            //Вывод всех Сейвов
            if (GUILayout.Button("Show Current Save Data"))
            {
                ISaveService service = CreateSaveService(manager.CurrentSaveType);
                GameData data = service.Load();
                Debug.Log(
                    $"{GetType().Name} | Current save data:\nPoints: {data.points}\nPlayTime: {data.playTime:F2} seconds");
            }

            // Сброс через ISaveService
            if (GUILayout.Button("Reset Saves (Current Mode)"))
            {
                if (EditorUtility.DisplayDialog("Reset Save Data",
                        $"Are you sure you want to reset all save data for {manager.CurrentSaveType} mode?",
                        "Yes", "No"))
                {
                    ISaveService service = CreateSaveService(manager.CurrentSaveType);
                    service.Reset();
                    Debug.Log($"{GetType().Name} | Reset completed for {manager.CurrentSaveType}.");
                }
            }
        }

        private ISaveService CreateSaveService(SaveManager.SaveType type)
        {
            return type == SaveManager.SaveType.PlayerPrefs
                ? new PlayerPrefsSaveService()
                : new JsonSaveService();
        }
#endif
    }
}