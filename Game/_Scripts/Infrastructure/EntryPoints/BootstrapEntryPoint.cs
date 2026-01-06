using Game.Infrastructure.StateMachine;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Game.Infrastructure.EntryPoints
{
    public class BootstrapEntryPoint : IStartable
    {
        private GlobalStateMachine _stateMachine;
        
        [Inject]
        public BootstrapEntryPoint(GlobalStateMachine stateMachine)
        {
            _stateMachine = stateMachine;
        }

        public void Start()
        {
            Debug.Log("Start Bootstrap entry point");
            _stateMachine.Initialize();
            _stateMachine.EnterPoint<BootstrapState>();
        }
    }
}
