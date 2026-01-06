using UnityEngine;
using VContainer;

namespace Game.Infrastructure.UI
{
    public abstract class BaseWindowPresenter
    {
        protected UIManager _uiManager;
        //private bool _isOpened;
        
        [Inject]
        protected BaseWindowPresenter(UIManager uiManager)
        {
            _uiManager = uiManager;
        }
        
        public virtual void Init() { }
        
        protected abstract BaseWindowView GetView();
        
        public virtual void Open(IOpenInfo openInfo)
        {
            //_isOpened = true;
        }
        
        public virtual void Close()
        {
            //_isOpened = false;
        }
        
        public void SetLastPositionInContainer() =>
            GetView().transform.SetAsLastSibling();
    }
}
