using Cysharp.Threading.Tasks;
using Game.Gameplay.UI.GameOver;
using Game.Infrastructure.UI;

namespace Game.Gameplay.StateMachine
{
    public class GameOverBState : BaseBattleState
    {
        private BehaviourLogic _behaviourLogic;
        private GameOverPresenter _gameOverPresenter;
        private UIManager _uiManager;
        public GameOverBState(UIManager uiManager, BattleStateMachine battleStateMachine, BehaviourLogic behaviourLogic)
            : base(battleStateMachine)
        {
            _uiManager = uiManager;
            _behaviourLogic = behaviourLogic;

        }

        public override void Enter()
        {
            
        }
        
        public override void Execute()
        {
            if (_behaviourLogic.ChackGameOver())
            {
                OpenWindowAfterWait().Forget();
                return;
            }
            _battleStateMachine.NextState();
        }
        
        private async UniTask OpenWindowAfterWait()
        {
            await UniTask.Delay(1000);

            _uiManager.OpenWindow<GameOverPresenter>(null);
        }

        public override void Exit()
        {
            
        }

    }
}