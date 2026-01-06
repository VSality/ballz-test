using System.Collections;
using UnityEngine;

namespace Game.Gameplay.Map
{
    public class MoveBall : MonoBehaviour 
    {
        public bool IsBusy { get; set; }
        
        private Rigidbody2D _rigidbody2D;
        private Vector2 _forward;
        private Collider2D _lastCollider;
        private bool _isStopMove;
        private float _dst;
        private Vector2 _aimPos;
        private Transform _tr;
        private Vector3 _lastReflectForward;
        private ICollisionHandler _collisionHandler;

        public void Init(ICollisionHandler collisionHandler)
        {
            _collisionHandler = collisionHandler;
            _rigidbody2D = GetComponent<Rigidbody2D>();
            _tr = transform;
            Reset();
        }
    
        public void Reset()
        {
            _forward = Vector2.up;
            _isStopMove = true;
            _rigidbody2D.velocity = Vector2.zero;
            _tr.position = new Vector3(-10f, -1f, 0f);
        }

        public void ToPool()
        {
            Reset();
            IsBusy = false;
        }
        
        public void SetPos(Vector2 pos) =>
            _tr.position = pos;
        
        void FixedUpdate () 
        {
            if (_isStopMove)
                return;

            var rch2D = Physics2D.Raycast(_rigidbody2D.position, _forward, 0.2f, 1<<6);
            Debug.DrawLine(transform.position, _rigidbody2D.position + _forward * 0.2f);

            if (rch2D)
            {
                if (_lastCollider != rch2D.collider)
                {
                    _lastCollider = rch2D.collider;
                    _lastReflectForward = Vector3.Reflect(_forward, rch2D.normal);
                    _collisionHandler.Collision(_lastCollider, this);
                    return;
                }
            }
        
            _rigidbody2D.velocity = _forward * 9;

            Vector2 virtualPos = _rigidbody2D.position + ((_forward * 9) / 3) * Time.fixedDeltaTime;
            rch2D = Physics2D.Raycast(virtualPos, _forward, 0.2f, 1 << 6);
            if (rch2D)
            {
                _rigidbody2D.velocity = ((_forward * 9) / 3);
            }
       
        }

        public void Reflect()
        {
            _forward = _lastReflectForward;
            _rigidbody2D.velocity = _forward * 9;
        }

        public void ContinueMove()
        {
            _rigidbody2D.velocity = _forward * 9;
        }
    
        public void SetDirection(Vector2 dir)
        {
            _forward = dir;
            _isStopMove = false;
        }
        
        public void Catch(Vector2 startAimPos)
        {
            _tr.position = new Vector2(_tr.position.x, startAimPos.y);
            ToPool();
        }
    }
}
