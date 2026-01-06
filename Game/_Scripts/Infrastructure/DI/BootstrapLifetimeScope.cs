using Game.Infrastructure.EntryPoints;
using VContainer;
using VContainer.Unity;

namespace Game.Infrastructure.DI
{
    public class BootstrapLifetimeScope : LifetimeScope
    {

        protected override void Configure(IContainerBuilder builder)
        {
            builder.RegisterEntryPoint<BootstrapEntryPoint>();
        }
    }
}
