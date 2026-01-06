using System;
using Game.Infrastructure.ScreenCurtain;
using Game.Infrastructure.UI;
using Game.Menu.UI.Main;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Game.Infrastructure.EntryPoints
{
    public class MenuEntryPoint : IStartable, IDisposable
    {
        private UIManager _uiManager;
        private CurtainPresenter _curtain;

        [Inject]
        public MenuEntryPoint( UIManager uiManager, CurtainPresenter curtain)
        {
            _curtain = curtain;
            _uiManager = uiManager;
        }

        public void Start()
        {
            Debug.Log("Start Menu entry point");
            
            _curtain.HideCurtain(null);
            _uiManager.OpenWindow<MainPresenter>(null);
        }

        public void Dispose()
        {
            
        }
        
    }
}
