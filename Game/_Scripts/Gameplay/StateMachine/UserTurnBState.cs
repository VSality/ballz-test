namespace Game.Gameplay.StateMachine
{
    public class UserTurnBState : BaseBattleState
    {
        private BehaviourLogic _behaviourLogic;
        public UserTurnBState(BattleStateMachine battleStateMachine, BehaviourLogic behaviourLogic)
            : base(battleStateMachine)
        {
            _behaviourLogic = behaviourLogic;
        }
        
        public override void Enter()
        {
            _behaviourLogic.OnUserTurnFinish += OnUserTurnFinish;
        }
        
        private void OnUserTurnFinish()
        {
            _battleStateMachine.NextState();
        }

        public override void Execute()
        {
            _behaviourLogic.StartUserTurn();
        }
        
        public override void Exit()
        {
            _behaviourLogic.OnUserTurnFinish -= OnUserTurnFinish;
        }
    }
}
