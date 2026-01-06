using Cysharp.Threading.Tasks;
using Game.Gameplay.StateMachine;
using Game.Infrastructure.UI;
using VContainer;

namespace Game.Gameplay.UI.GameOver
{
    public class GameOverPresenter : BaseWindowPresenter
    {
        private GameOverView _gameOverView;
        private BattleUserData _battleUserData;
        private SpeedGameSystem _speedGameSystem;
        private BattleStateMachine _battleStateMachine;
        private GameplayController _gameplayController;

        [Inject]
        public GameOverPresenter(UIManager uiManager, GameOverView gameOverView, BattleUserData battleUserData,
            SpeedGameSystem speedGameSystem, GameplayController gameplayController)
            : base(uiManager)
        {
            _gameplayController = gameplayController;
            _speedGameSystem = speedGameSystem;
            _battleUserData = battleUserData;
            _gameOverView = gameOverView;

        }
        
        public override void Init()
        {
            _gameOverView.OnHomeClick += () =>
            {
                _gameplayController.ToMenu();
                //Close();
            };

            _gameOverView.OnRestartClick += () =>
            {
                _gameplayController.RestartBattle();
                Close();
            };

        }
        
        protected override BaseWindowView GetView() => _gameOverView;

        public override void Open(IOpenInfo openInfo)
        {
            base.Open(openInfo);
            _gameOverView.Open();
            
            _speedGameSystem.SetSpeedUp(false);
            
            _gameOverView.SetScore(_battleUserData.Score);
        }
        

        public override void Close()
        {
            base.Close();
            _gameOverView.Close();
        }

    }
}
