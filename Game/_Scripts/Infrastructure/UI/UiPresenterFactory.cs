using VContainer;

namespace Game.Infrastructure.UI
{
    public class UiPresenterFactory : IUiPresenterFactory
    {
        private readonly IObjectResolver _container;

        [Inject]
        public UiPresenterFactory(IObjectResolver container) =>
            _container = container;
        
        public BaseWindowPresenter CreatePresenter<TPresenter>()
            where TPresenter : BaseWindowPresenter
        {
            var presenter = _container.Resolve<TPresenter>();
            presenter.Init();
            
            return presenter;
        }
    }
}
