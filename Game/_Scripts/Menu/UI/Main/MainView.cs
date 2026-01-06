using System;
using Game.Infrastructure.UI;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Game.Menu.UI.Main
{
    public class MainView : BaseWindowView
    {
        [SerializeField] private Button _playBtn;
        [SerializeField] private Button _likeBtn;
        [SerializeField] private Button _adsBtn;

        public event UnityAction OnPlayClick
        {
            add { _playBtn.onClick.AddListener(value); }
            remove { _playBtn.onClick.RemoveListener(value); }
        }
        
        public event UnityAction OnLikeClick
        {
            add { _likeBtn.onClick.AddListener(value); }
            remove { _likeBtn.onClick.RemoveListener(value); }
        }
        
        public event UnityAction OnAdsClick
        {
            add { _adsBtn.onClick.AddListener(value); }
            remove { _adsBtn.onClick.RemoveListener(value); }
        }

        public override void Open()
        {
            base.Open();
        }

        public override void Close()
        {
            base.Close();
            
        }
    }
}
