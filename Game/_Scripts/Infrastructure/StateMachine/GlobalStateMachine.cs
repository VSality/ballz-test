using System;
using System.Collections.Generic;
using VContainer;
namespace Game.Infrastructure.StateMachine
{

    public class GlobalStateMachine : IDisposable
    {
        private IExitableState _activeState;
        private readonly Dictionary<Type, IExitableState> _states = new ();
        private GlobalMachineStateFactory _stateFactory;


        [Inject]
        public GlobalStateMachine(GlobalMachineStateFactory stateFactory)
        {
            _stateFactory = stateFactory;
        }

        public void Initialize()
        {
            _states.Add(typeof(BootstrapState), _stateFactory.GetState<BootstrapState>());
            _states.Add(typeof(MenuState), _stateFactory.GetState<MenuState>());
            _states.Add(typeof(GameplayState), _stateFactory.GetState<GameplayState>());
        }

        public void EnterPoint<T>() where T : class, IState
        {
            IState state = ChangeState<T>();

            state.Enter();
        }

        public void EnterPoint<T, TPayload>(TPayload payload) where T : class, IPayloadState<TPayload>
        {
            T state = ChangeState<T>();

            state.Enter(payload);
            _activeState = state;
        }

        private T ChangeState<T>() where T : class, IExitableState
        {
            _activeState?.Exit();
            T state = _states[typeof(T)] as T;

            _activeState = state;
            return state;
        }


        public void Dispose()
        {

        }
    }


}
