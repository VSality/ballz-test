
namespace Game.Gameplay.StateMachine
{
    public abstract class BaseBattleState : IGPState
    {
        protected BattleStateMachine _battleStateMachine;
        
        protected BaseBattleState(BattleStateMachine battleStateMachine)
        {
            _battleStateMachine = battleStateMachine;
        }
        
        public abstract void Enter();
        public abstract void Execute();
        public abstract void Exit();
    }
}
