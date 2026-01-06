using Game.Infrastructure.Enums;
using Game.Infrastructure.ScenesLoader;
using Game.Infrastructure.ScreenCurtain;
using VContainer;

namespace Game.Infrastructure.StateMachine
{
    public class MenuState : IPayloadState<SceneName>
    {
        private ISceneLoader _sceneLoader;
        private CurtainPresenter _curtainPresenter;

        [Inject]
        public MenuState(ISceneLoader sceneLoader, CurtainPresenter curtainPresenter)
        {
            _curtainPresenter = curtainPresenter;
            _sceneLoader = sceneLoader;
        }

        public void Enter(SceneName nameScene)
        {
            _curtainPresenter.ShowCurtain(() =>
            {
                _sceneLoader.LoadNewScene(nameScene, null);
            });
            
        }

        public void Exit()
        {

        }
    }
}
