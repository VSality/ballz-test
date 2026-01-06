using UnityEngine;

namespace Game.Gameplay.Effects
{
    public interface IEffectsSystem
    {
        void RiseUserBallExplosionFX(Vector2 pos);
        void RiseDestroyBrickFX(Vector2 brickPos);
        void RiseDestroyBonusBallFX(Vector2 brickPos);
        void CollisionBrick(Vector2 brickPos, Color brickColor);
        
        void Init();
        
    }
}
