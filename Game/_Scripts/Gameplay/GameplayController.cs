using System;
using Cysharp.Threading.Tasks;
using Game.Gameplay.Effects;
using Game.Gameplay.Map.Views;
using Game.Gameplay.StateMachine;
using Game.Gameplay.UI.Hud;
using Game.Infrastructure.Enums;
using Game.Infrastructure.StateMachine;
using UnityEngine;
using VContainer;

namespace Game.Gameplay
{

    public class GameplayController
    {
        private MapView _mapView;
        private BallsController _ballsController;
        private BallsView _ballsView;
        private readonly BehaviourLogic _gameLogic;
        private IEffectsSystem _effectsSystem;
        private BattleStateMachine _battleStateMachine;
        private HudPresenter _hudPresenter;
        private BattleUserData _battleUserData;
        private GlobalStateMachine _globalStateMachine;

        [Inject]
        public GameplayController(GlobalStateMachine globalStateMachine, BattleStateMachine battleStateMachine, 
            BehaviourLogic behaviourLogic, IEffectsSystem effectsSystem, HudPresenter hudPresenter,
            BattleUserData battleUserData)
        {
            _globalStateMachine = globalStateMachine;
            _battleUserData = battleUserData;
            _hudPresenter = hudPresenter;
            _battleStateMachine = battleStateMachine;
            _effectsSystem = effectsSystem;
            _gameLogic = behaviourLogic;
        }

        public void Start()
        {
            try
            {
                _hudPresenter.Init();
                _effectsSystem.Init();
                _gameLogic.Init();
                
                _battleUserData.ResetToDefault();
                _battleStateMachine.StartMachine();
            }
            catch (Exception e)
            {
                Debug.LogException(e);
            }
            
        }
        
        public void RestartBattle()
        {
            ClearBattleAsync().Forget();
            _battleUserData.ResetToDefault();
            
        }

        private async UniTask ClearBattleAsync()
        {
            await _gameLogic.ResetAsync();
            await UniTask.Delay(500);
            
            _battleStateMachine.StartMachine();
        }
        
        public void ToMenu()
        {
            _globalStateMachine.EnterPoint<MenuState, SceneName>(SceneName.Menu);
        }
    }

}
