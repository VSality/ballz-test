using Game.Infrastructure.Enums;
using Game.Infrastructure.Services.Save;
using Game.Infrastructure.StateMachine;
using Game.Infrastructure.UI;
using UnityEngine;
using VContainer;

namespace Game.Menu.UI.Main
{
    public class MainPresenter : BaseWindowPresenter
    {
        private MainView _view;
        private GlobalStateMachine _globalState;
        private MainView _mainView;

        [Inject]
        public MainPresenter(UIManager uiManager, GlobalStateMachine globalState, MainView mainView)
            : base(uiManager)
        {
            _view = mainView;
            _globalState = globalState;
        }
        
        protected override BaseWindowView GetView() => _view;

        public override void Open(IOpenInfo openInfo)
        {
            base.Open(openInfo);
            _view.Open();

            _view.OnPlayClick += OnPlayClick;
        }
        
        private void OnPlayClick()
        {
            Close();
            _globalState.EnterPoint<GameplayState, SceneName>(SceneName.Gameplay);
        }

        public override void Close()
        {
            base.Close();
            _view.Close();
            _view.OnPlayClick -= OnPlayClick;
        }
    }
}
