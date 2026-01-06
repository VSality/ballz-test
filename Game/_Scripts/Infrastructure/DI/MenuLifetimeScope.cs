using Game.Infrastructure.EntryPoints;
using Game.Infrastructure.UI;
using Game.Menu.UI.Main;
using UnityEngine;
using VContainer;
using VContainer.Unity;


namespace Game.Infrastructure.DI
{
    
    public class MenuLifetimeScope : LifetimeScope
    {
        [SerializeField] private RectTransform _viewsContainer;
        [SerializeField] private MainView _mainView;
        
        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterEntryPoint<MenuEntryPoint>();
            
            builder.RegisterComponent(_viewsContainer);
            
            builder.Register<UIManager>(Lifetime.Scoped);
            builder.Register<IUiPresenterFactory, UiPresenterFactory>(Lifetime.Scoped);

            builder.Register<MainPresenter>(Lifetime.Scoped);
            builder.RegisterComponent(_mainView);
        }
        
       
    }
}
