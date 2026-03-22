// _Source/Managers/SaveManager.cs
using UnityEngine;

namespace _Source.Managers
{
    public class SaveManager : MonoBehaviour
    {
        public enum SaveType { PlayerPrefs, Json }

        [SerializeField] private SaveType saveType = SaveType.PlayerPrefs;

        public SaveType CurrentSaveType => saveType;

      
    }
}