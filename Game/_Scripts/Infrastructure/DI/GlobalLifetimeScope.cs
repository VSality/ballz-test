using Game.Infrastructure.ScenesLoader;
using Game.Infrastructure.ScreenCurtain;
using Game.Infrastructure.Services.Assets;
using Game.Infrastructure.Services.Data;
using Game.Infrastructure.Services.Save;
using Game.Infrastructure.StateMachine;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Game.Infrastructure.DI
{
    public class GlobalLifetimeScope : LifetimeScope
    {
        [Space(50)]
        [SerializeField] private ScreenCurtainView _screenCurtainView;
        
        protected override void Configure(IContainerBuilder builder)
        {
            Debug.Log("GlobalScope Bind");
            builder.Register<IAssetsService, FromResourcesProvider>(Lifetime.Scoped);
            builder.Register<IDataService, DataService>(Lifetime.Scoped);
            builder.Register<ISceneLoader, SceneLoader>(Lifetime.Singleton);
            builder.Register<SaveService>(Lifetime.Scoped).AsImplementedInterfaces().AsSelf();
            
            builder.Register<GlobalStateMachine>(Lifetime.Singleton);
            builder.Register<BootstrapState>(Lifetime.Scoped);
            builder.Register<GameplayState>(Lifetime.Scoped);
            builder.Register<MenuState>(Lifetime.Scoped);
            builder.Register<GlobalMachineStateFactory>(Lifetime.Scoped);
            
            builder.RegisterComponent(_screenCurtainView);
            builder.Register<CurtainPresenter>(Lifetime.Singleton);
        }
    }
}
