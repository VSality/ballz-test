using System.Collections;
using System.Collections.Generic;
using System.Threading;
using Cysharp.Threading.Tasks;
using UnityEngine;

namespace Game.Gameplay.Map.Views
{
    public abstract class CallBaseView : MonoBehaviour
    {
        public int InstId { get; private set; }
        public bool IsBusy { get; protected set; }
        public int X => GetNode().X;
        public int Y => GetNode().Y;
        public Vector2 Pos => _tr.position;
        public abstract Node.NodeType BlockType { get; }
        
        protected Transform _tr;
        protected MapView _mapView;
        private float _speedFall = 10f;

        public virtual void Init(MapView mapView)
        {
            _mapView = mapView;
            _tr = transform;
            InstId = gameObject.GetHashCode();
        }

        protected abstract Node GetNode();
        public abstract void SetNode(Node node);
        
        public void SetBusy(bool isBusy) =>
            IsBusy = isBusy;
    
        public void SetPos(Vector2 pos) => 
            _tr.position = pos;

        public virtual void UpdateView()
        {
            
        }
        
        public async UniTask Move(Vector2 target)
        {
            await MoveToTargetAsync(target, _speedFall);
        }
        
        private IEnumerator MoveToTargetAsync(Vector3 destination, float speed)
        {
            while (Vector3.Distance(_tr.position, destination) > 0.01f)
            {
                _tr.position = Vector2.Lerp(_tr.position, destination, speed * Time.deltaTime);
                yield return null;
            }

            _tr.position = destination;
        }
    }
}
