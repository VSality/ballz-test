using UnityEngine;

namespace Game.Gameplay.Map
{
    public class MapCollisionHandler : ICollisionHandler
    {
        private BehaviourLogic _behaviourLogic;

        public MapCollisionHandler(BehaviourLogic behaviourLogic)
        {
            _behaviourLogic = behaviourLogic;
        }

        public void Collision(Collider2D collider, MoveBall ball)
        {
            if (collider.CompareTag("Wall"))
            {
                _behaviourLogic.WallCollision(collider, ball);
                return;
            }
            
            if (collider.CompareTag("Brick"))
            {
                _behaviourLogic.BrickCollision(collider, ball);
                return;
            }

            if (collider.CompareTag("Bonus"))
            {
                _behaviourLogic.BonusCollision(collider, ball);
                return;
            }

            if (collider.CompareTag("Shelf"))
                _behaviourLogic.ShelfCollision(collider, ball);
        }
    }
}
