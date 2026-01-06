
using Game.Gameplay.StateMachine;
using VContainer;
namespace Game.Gameplay.UI.Hud
{
    public class HudPresenter
    {
        private HudView _hudView;
        private BattleUserData _battleUserData;
        private SpeedGameSystem _speedGameSystem;
        private BattleStateMachine _battleStateMachine;

        [Inject]
        public HudPresenter(HudView hudView, BattleUserData battleUserData, SpeedGameSystem speedGameSystem,
            BattleStateMachine battleStateMachine)
        {
            _battleStateMachine = battleStateMachine;
            _speedGameSystem = speedGameSystem;
            _battleUserData = battleUserData;
            _hudView = hudView;

        }
        
        public void Init()
        {
            _hudView.Init();
            
            _battleStateMachine.OnStateChange += (state) =>
                _hudView.OnBattleStateChange(state);
                
            _battleUserData.OnScoreChange += (score) =>
                _hudView.OnScoreChange(score);
            
            //_hudView.OnPauseBtnClick += () => 
            _hudView.OnSpeedUpBtnPress += () => 
                SetSpeedUp(true);
            
            _hudView.OnSpeedUpBtnUp += () => 
                SetSpeedUp(false);
        }
        
        private void SetSpeedUp(bool isActive)
        {
            _speedGameSystem.SetSpeedUp(isActive);
        }

    }
}
