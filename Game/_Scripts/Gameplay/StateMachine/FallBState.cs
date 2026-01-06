
using Game.Gameplay.Map;
namespace Game.Gameplay.StateMachine
{
    public class FallBState : BaseBattleState
    {
        private MapField _mapField;
        public FallBState(BattleStateMachine battleStateMachine, MapField mapField) : base(battleStateMachine)
        {
            _mapField = mapField;
        }

        public override void Enter()
        {
            _mapField.OnFinishFall += OnStateComplete;
        }
        
        public override void Execute()
        {
            _mapField.FallStep();
        }
        
        private void OnStateComplete()
        {
            _battleStateMachine.NextState();
        }
        
        public override void Exit()
        {
            _mapField.OnFinishFall -= OnStateComplete;
        }
    }
}