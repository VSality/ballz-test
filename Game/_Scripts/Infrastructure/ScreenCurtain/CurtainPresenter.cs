using System;
using VContainer;

namespace Game.Infrastructure.ScreenCurtain
{
    public class CurtainPresenter
    {
        private ScreenCurtainView _screenCurtainView;
        
        [Inject]
        public CurtainPresenter(ScreenCurtainView screenCurtainView)
        {
            _screenCurtainView = screenCurtainView;
        }

        public void ShowCurtain(Action onComplete)
        {
            _screenCurtainView.SetActive(true, onComplete);
        }
        
        public void HideCurtain(Action onComplete)
        {
            _screenCurtainView.SetActive(false, onComplete);
        }
    }
}
