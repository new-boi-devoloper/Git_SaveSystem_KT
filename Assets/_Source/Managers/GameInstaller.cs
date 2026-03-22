// _Source/Installers/GameInstaller.cs
using _Source.Data;
using _Source.Managers;
using _Source.Repositories;
using _Source.SaveHandlers;
using UnityEngine;
using Zenject;

namespace _Source.Installers
{
    public class GameInstaller : MonoInstaller
    {
        [SerializeField] private SaveManager saveManager;

        public override void InstallBindings()
        {
            // Debug.Log($"{GetType().Name} | InstallBindings");

            Container.Bind<GameDataRepository>().AsSingle();

            if (saveManager.CurrentSaveType == SaveManager.SaveType.PlayerPrefs)
            {
                Container.Bind<ISaveService>().To<PlayerPrefsSaveService>().AsSingle();
                Debug.Log($"{GetType().Name} | Using PlayerPrefsSaveService");
            }
            else
            {
                Container.Bind<ISaveService>().To<JsonSaveService>().AsSingle();
                Debug.Log($"{GetType().Name} | Using JsonSaveService");
            }
            
        }
    }
}