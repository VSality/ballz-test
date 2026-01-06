using System;
using DG.Tweening;
using UnityEngine;
namespace Game.Infrastructure.ScreenCurtain
{
    public class ScreenCurtainView : MonoBehaviour
    {
        [SerializeField] private CanvasGroup _canvasGroup;
    
        public void SetActive(bool isActive, Action onComplete)
        {
            if (isActive)
            {
                gameObject.SetActive(true);
                _canvasGroup.DOFade(1, 0.3f)
                    .From(0)
                    .OnComplete(() =>
                    {
                        onComplete?.Invoke();
                    });
            }
            else
            {
                _canvasGroup.DOFade(0, 0.3f)
                   .From(1)
                   .OnComplete(() =>
                   {
                       gameObject.SetActive(false);
                       onComplete?.Invoke();
                   });
            }
            
        }
    }
}
