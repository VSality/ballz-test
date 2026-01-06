using System;
using System.Collections.Generic;
using Game.Gameplay.Map;
using Game.Infrastructure.UI;
using VContainer;

namespace Game.Gameplay.StateMachine
{
    public class BattleStateMachine
    {
        public event Action<IGPState> OnStateChange;
        
        private List<IGPState> _states = new ();
        private int _currStateIndex;

        [Inject]
        public BattleStateMachine(MapField mapField, BehaviourLogic behaviourLogic, BattleUserData battleUserData,
             UIManager uiManager)
        {
            _states.Add(new GenLineBState(this, mapField, battleUserData));
            _states.Add(new FallBState(this, mapField));
            _states.Add(new GameOverBState(uiManager, this, behaviourLogic));
            _states.Add(new UserTurnBState(this, behaviourLogic));
        }

        public void StartMachine()
        {
            if(_currStateIndex >= 0)
                _states[_currStateIndex].Exit();
            
            _currStateIndex = -1;
            NextState();
        }

        public void NextState()
        {
            if(_currStateIndex >= 0)
                _states[_currStateIndex].Exit();
            
            _currStateIndex++;
            if (_currStateIndex >= _states.Count)
                _currStateIndex = 0;
            
            OnStateChange?.Invoke(_states[_currStateIndex]);
            
            _states[_currStateIndex].Enter();
            _states[_currStateIndex].Execute();
        }
    }
}
