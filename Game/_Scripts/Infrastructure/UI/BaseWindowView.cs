using DG.Tweening;
using UnityEngine;
namespace Game.Infrastructure.UI
{
    public abstract class BaseWindowView : MonoBehaviour
    {
        private CanvasGroup _canvasGroup;
        protected IOpenInfo _openInfo;
        protected bool _isOpened;

        public virtual void Init()
        {
            _canvasGroup = GetComponent<CanvasGroup>();
        }

        public virtual void Open()
        {
            gameObject.SetActive(true);
            if (_canvasGroup != null)
            {
                _canvasGroup.DOFade(1, 0.5f)
                    .From(0);
            }
            
        }

        public virtual void Close()
        {
            if (_canvasGroup != null)
            {
                _canvasGroup.DOFade(0, 0.5f)
                    .From(1)
                    .OnComplete(() => gameObject.SetActive(false));
                return;
            }
            gameObject.SetActive(false);
        }
    }
}
