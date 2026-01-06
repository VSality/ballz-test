using System;
using System.Collections.Generic;
using VContainer;

namespace Game.Infrastructure.UI
{
    public class UIManager : IDisposable
    {
        private readonly Dictionary<Type, BaseWindowPresenter> _windows = new ();
        private IUiPresenterFactory _uiPresenterFactory;
        
        [Inject]
        public UIManager(IUiPresenterFactory uiPresenterFactory)
        {
            _uiPresenterFactory = uiPresenterFactory;
        }

        public void Init()
        {
            
        }
        
        public void Load()
        {
            
        }
        
        public void OpenWindow<TPresenter>(IOpenInfo openInfo) where TPresenter : BaseWindowPresenter
        {
            var presenter = GetBasePresenter<TPresenter>();
            Open(presenter, openInfo);
        }

        private BaseWindowPresenter GetBasePresenter<TPresenter>() where TPresenter : BaseWindowPresenter
        {
            if (_windows.TryGetValue(typeof(TPresenter), out var basePres))
                return basePres;
            
            var created = _uiPresenterFactory.CreatePresenter<TPresenter>();
            _windows.Add(created.GetType(), created);
            return created;
        }

        private void Open(BaseWindowPresenter presenter, IOpenInfo openInfo)
        {
            presenter.SetLastPositionInContainer();
            presenter.Open(openInfo);
        }

        public void Dispose()
        {
            
        }
    }
}