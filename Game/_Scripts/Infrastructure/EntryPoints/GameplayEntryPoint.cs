using System;
using Game.Gameplay;
using Game.Infrastructure.ScreenCurtain;
using Game.Infrastructure.Services.Input;
using Game.Infrastructure.Services.Save;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Game.Infrastructure.EntryPoints
{
    public class GameplayEntryPoint : IStartable
    {
        private GameplayController _gameplayController;
        private CurtainPresenter _curtain;

        [Inject]
        public GameplayEntryPoint( GameplayController gameplayController, CurtainPresenter curtain)
        {
            _gameplayController = gameplayController;
            _curtain = curtain;
        }
  
        public void Start()
        {
            Debug.Log("GameplayEntryPoint Start");
            _gameplayController.Start();
            _curtain.HideCurtain(null);
        }
    }
}
