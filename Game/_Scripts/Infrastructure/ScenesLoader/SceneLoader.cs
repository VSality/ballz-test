using System;
using System.Collections;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Game.Infrastructure.Enums;
using Game.Infrastructure.ScreenCurtain;
using UnityEngine;
using UnityEngine.SceneManagement;
using VContainer;

namespace Game.Infrastructure.ScenesLoader
{
    public class SceneLoader : ISceneLoader
    {
        private Dictionary<SceneName, string> _scenesNames = new ()
        {
            { SceneName.Init, "Init" },
            { SceneName.Menu, "Menu" },
            { SceneName.Gameplay, "Gameplay" },
        };
        
        
        private Coroutine _coroutine;

        [Inject]
        public SceneLoader()
        {
            
        }
        
        public async UniTask LoadNewScene(SceneName sceneName, Action<SceneName> onLoaded = null)
        {
            if (SceneManager.GetActiveScene().name == sceneName.ToString())
            {
                onLoaded?.Invoke(sceneName);
            }
            
            await SceneManager.LoadSceneAsync(sceneName.ToString());

            onLoaded?.Invoke(sceneName);
        }
       
    }

}
