using UnityEngine;

namespace Game.Gameplay.Map
{
    public interface ICollisionHandler
    {
        void Collision(Collider2D collider, MoveBall ball);
    }

}
