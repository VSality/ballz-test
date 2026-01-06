using System.Collections.Generic;
using Game.Gameplay.SO;
using UnityEngine;
using VContainer;

namespace Game.Gameplay.Effects
{
    public class EffectsSystem : IEffectsSystem
    {
        private EffectsSettings _effectsSettings;
        private List<BrickCollisionFX> _bricksCollisionFXBuffer = new (10);
        private List<ParticleSystem> _bricksDestroyFXBuffer = new (10);
        private List<ParticleSystem> _bonusPickUpFXBuffer = new (5);
        
        private ParticleSystem _userBallExplosionFX;
        private Vector2 _bufferPos = new (-10f, 0f);

        [Inject]
        public EffectsSystem(EffectsSettings effectsSettings)
        {
            _effectsSettings = effectsSettings;
        }
        
        public void Init()
        {
            for (int i = 0; i < 10; i++)
            {
                var ps = CreateBrickDestroyFX();
                _bricksDestroyFXBuffer.Add(ps);
            }
            
            for (int i = 0; i < 10; i++)
            {
                var ps = CreateBrickCollisionFX();
                _bricksCollisionFXBuffer.Add(ps);
            }
            
            for (int i = 0; i < 5; i++)
            {
                var ps = CreatePickUpBonusFX();
                _bonusPickUpFXBuffer.Add(ps);
            }
            
            _userBallExplosionFX = UnityEngine.Object.Instantiate(_effectsSettings.GameOverEffectPref,
                _bufferPos, Quaternion.identity);
        }
        
        public void RiseUserBallExplosionFX(Vector2 pos)
        {
            var ps = _userBallExplosionFX;
            ps.transform.position = pos;
            ps.Play();
        }
        
        public void RiseDestroyBrickFX(Vector2 pos)
        {
            var ps = GetFreeBrickDestroy();
            ps.transform.position = pos;
            ps.Play();
        }
        
        public void RiseDestroyBonusBallFX(Vector2 pos)
        {
            var ps = GetFreeBonusBallDestroy();
            ps.transform.position = pos;
            ps.Play();
        }
        
        public void CollisionBrick(Vector2 brickPos, Color brickColor)
        {
            var bc = GetFreeBrickCollision();
            bc.transform.position = brickPos;
            bc.SetColor(brickColor);
            bc.Play();
        }

        private BrickCollisionFX GetFreeBrickCollision()
        {
            var freeItem = _bricksCollisionFXBuffer.Find(x 
                => !x.IsAlive);
            if (freeItem == null)
            {
                freeItem = CreateBrickCollisionFX();
                _bricksCollisionFXBuffer.Add(freeItem);
            }
            return freeItem;
        }
        
        private ParticleSystem GetFreeBrickDestroy()
        {
            var freeItem = _bricksDestroyFXBuffer.Find(x 
                => !x.IsAlive(true));
            if (freeItem == null)
            {
                freeItem = CreateBrickDestroyFX();
                _bricksDestroyFXBuffer.Add(freeItem);
            }
            return freeItem;
        }
        
        private ParticleSystem GetFreeBonusBallDestroy()
        {
            var freeItem = _bonusPickUpFXBuffer.Find(x 
                => !x.IsAlive(true));
            if (freeItem == null)
            {
                freeItem = CreatePickUpBonusFX();
                _bonusPickUpFXBuffer.Add(freeItem);
            }
            return freeItem;
        }
        
        private ParticleSystem CreatePickUpBonusFX()
        {
            return UnityEngine.Object.Instantiate(_effectsSettings.PickUpBonusEffectPref,
                _bufferPos, Quaternion.identity);
        }
        
        private BrickCollisionFX CreateBrickCollisionFX()
        {
            return UnityEngine.Object.Instantiate(_effectsSettings.BrickCollisionEffectPref,
                _bufferPos, Quaternion.identity);
        }
        
        private ParticleSystem CreateBrickDestroyFX()
        {
            return UnityEngine.Object.Instantiate(_effectsSettings.BrickDestroyEffectPref,
                _bufferPos, Quaternion.identity);
        }
        
       
    }
}
