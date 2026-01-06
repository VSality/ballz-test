using Cysharp.Threading.Tasks;
using Game.Infrastructure.Enums;
using Game.Infrastructure.ScenesLoader;
using Game.Infrastructure.ScreenCurtain;
using VContainer;
namespace Game.Infrastructure.StateMachine
{
    public class GameplayState : IPayloadState<SceneName>
    {
        private readonly ISceneLoader _sceneLoadService;
        private CurtainPresenter _curtain;

        [Inject]
        public GameplayState(ISceneLoader sceneLoadService, CurtainPresenter curtain)
        {
            _curtain = curtain;
            _sceneLoadService = sceneLoadService;
        }

        public void Enter(SceneName nameScene)
        {
            _curtain.ShowCurtain(() =>
            {
                _sceneLoadService.LoadNewScene(nameScene, null).Forget();
            });
            
        }

        public void Exit()
        {

        }
    }
}
