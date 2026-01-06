using VContainer;
namespace Game.Infrastructure.StateMachine
{
    public class GlobalMachineStateFactory
    {
        private readonly IObjectResolver _container;

        [Inject]
        public GlobalMachineStateFactory(IObjectResolver container) =>
            _container = container;

        public T GetState<T>() where T : IExitableState =>
            _container.Resolve<T>();
    }
}
