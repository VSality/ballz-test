using System.Collections.Generic;
using System.Numerics;
using Game.Infrastructure.Enums;
using UnityEngine;
using VContainer;
using Vector2 = UnityEngine.Vector2;
namespace Game.Infrastructure.StateMachine
{
    public class BootstrapState : IState
    {
        private GlobalStateMachine _globalStateMachine;

        [Inject]
        public BootstrapState(GlobalStateMachine globalStateMachine)
        {
            _globalStateMachine = globalStateMachine;
        }

        public void Enter()
        {
            InitServices();
        }

        private void InitServices()
        {
            
            OnServicesInited();
        }

        private void OnServicesInited()
        {
            _globalStateMachine.EnterPoint<MenuState, SceneName>(SceneName.Menu);
        }

        public void Exit() { }
    }
}
