using Game.Gameplay.SO;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Game.Gameplay._Installers
{
    public class SettingsGpInstaller : MonoBehaviour, IInstaller
    {
        [SerializeField] private EffectsSettings _effectsSettings;
        [SerializeField] private BricksColorSettings _brickColorsSettings;
        [SerializeField] private BricksNumbersAsset _bricksNumbersAsset;
        [SerializeField] private GameSettings _gameSettings;
        
        public void Install(IContainerBuilder builder)
        {
            builder.RegisterComponent(_effectsSettings);
            builder.RegisterComponent(_brickColorsSettings);
            builder.RegisterComponent(_bricksNumbersAsset);
            builder.RegisterComponent(_gameSettings);
            
        }
    }
}
