using Game.Gameplay.Map;

namespace Game.Gameplay.StateMachine
{
    public class GenLineBState : BaseBattleState
    {
        private MapField _mapField;
        private BattleUserData _battleUserData;
        
        public GenLineBState(BattleStateMachine battleStateMachine, MapField mapField, BattleUserData battleUserData)
            : base(battleStateMachine)
        {
            _battleUserData = battleUserData;
            _mapField = mapField;
        }

        public override void Enter()
        {
            _battleUserData.AddScore(1);
        }
        
        public override void Execute()
        {
            _mapField.GenLine();
            _battleStateMachine.NextState();
        }
        
        public override void Exit()
        {
            
        }
    }
}