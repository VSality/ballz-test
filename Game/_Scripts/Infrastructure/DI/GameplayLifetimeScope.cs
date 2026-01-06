using Game.Gameplay;
using Game.Gameplay.Effects;
using Game.Gameplay.Input;
using Game.Gameplay.Map;
using Game.Gameplay.Map.Views;
using Game.Gameplay.SO;
using Game.Gameplay.StateMachine;
using Game.Infrastructure.EntryPoints;
using Game.Infrastructure.Services.Input;
using UnityEngine;
using UnityEngine.Serialization;
using VContainer;
using VContainer.Unity;

namespace Game.Infrastructure.DI
{
    public class GameplayLifetimeScope : LifetimeScope
    {
        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterEntryPoint<GameplayEntryPoint>();
            
            InstallersRegister(builder);

            UserDataRegister(builder);
            BattleRegister(builder);

            StateMachineRegister(builder);
        }
        
        private void InstallersRegister(IContainerBuilder builder)
        {
            var installers = GetComponentsInChildren<IInstaller>();
            foreach (var installer in installers)
                installer.Install(builder);
        }
        
        private static void StateMachineRegister(IContainerBuilder builder)
        {
            builder.Register<BattleStateMachine>(Lifetime.Scoped);
        }
        
        private static void BattleRegister(IContainerBuilder builder)
        {
            builder.Register<GameplayController>(Lifetime.Scoped);
            builder.Register<EditorInputSystem>(Lifetime.Scoped).As<ITickable, IInputSystem>();
            builder.Register<BehaviourLogic>(Lifetime.Scoped);
            builder.Register<MapField>(Lifetime.Scoped);
            builder.Register<BallsController>(Lifetime.Scoped).As<ITickable>().AsSelf();
            builder.Register<EffectsSystem>(Lifetime.Scoped).As<IEffectsSystem>().AsSelf();
            builder.Register<SpeedGameSystem>(Lifetime.Scoped);
        }
        
        private static void UserDataRegister(IContainerBuilder builder)
        {
            builder.Register<BattleUserData>(Lifetime.Scoped).As<IReadBattleUserData>().AsSelf();
        }


    }
}
