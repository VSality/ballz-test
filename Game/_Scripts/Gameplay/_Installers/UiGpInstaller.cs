using Game.Gameplay.Map.Views;
using Game.Gameplay.UI.GameOver;
using Game.Gameplay.UI.Hud;
using Game.Infrastructure.UI;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Game.Gameplay._Installers
{
    public class UiGpInstaller : MonoBehaviour, IInstaller
    {
        [SerializeField] private MapView _mapView;
        [SerializeField] private BallsView _ballsView;
        [SerializeField] private HudView _hudView;
        [SerializeField] private GameOverView _gameoverView;
        
        public void Install(IContainerBuilder builder)
        {
            builder.Register<IUiPresenterFactory, UiPresenterFactory>(Lifetime.Scoped);
            builder.Register<UIManager>(Lifetime.Scoped);
            builder.Register<HudPresenter>(Lifetime.Scoped);
            builder.Register<GameOverPresenter>(Lifetime.Scoped);
            
            builder.RegisterComponent(_hudView);
            builder.RegisterComponent(_gameoverView);
            
            builder.RegisterComponent(_mapView);
            builder.RegisterComponent(_ballsView);
            
        }
    }

}
