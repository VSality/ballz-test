using Game.Gameplay.Effects;
using UnityEngine;

namespace Game.Gameplay.SO
{
    [CreateAssetMenu(fileName = "EffectsSettings", menuName = "Gameplay/EffectsSettings", order = 1)]
    public class EffectsSettings : ScriptableObject
    {
        [SerializeField] private ParticleSystem _gameOverEffectPref;
        [SerializeField] private ParticleSystem _pickUpBonusEffectPref;
        [SerializeField] private BrickCollisionFX _brickCollisionEffectPref;
        [SerializeField] private ParticleSystem _brickDestroyEffectPref;

        public ParticleSystem GameOverEffectPref => _gameOverEffectPref;
        public ParticleSystem PickUpBonusEffectPref => _pickUpBonusEffectPref;
        public BrickCollisionFX BrickCollisionEffectPref => _brickCollisionEffectPref;
        public ParticleSystem BrickDestroyEffectPref => _brickDestroyEffectPref;
    }
}
