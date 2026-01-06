using System;
using System.Collections.Generic;
using Cysharp.Threading.Tasks;
using Game.Gameplay.Effects;
using Game.Gameplay.SO;
using UnityEngine;
using VContainer;

namespace Game.Gameplay.Map.Views
{
    public class MapView : MonoBehaviour
    {
        [SerializeField] private List<CallBaseView> _callsInstPrefs = new();
        
        public event Action OnFinishFall;
        
        private List<CallBaseView> _callsViews = new ();
        private IEffectsSystem _effectsSystem;
        private BricksColorSettings _bricksColorSettings;
        private BricksNumbersAsset _bricksNumbersAsset;
        
        private const float _xOffset = 0.8f;
        private const float _yOffset = 0.8f;
        private const float _startXOffset = -2.39f;
        private const float _startYOffset = -3.18f;

        [Inject]
        public void Construct(IEffectsSystem effectsSystem, BricksColorSettings bricksColorSettings,
            BricksNumbersAsset bricksNumbersAsset)
        {
            _bricksNumbersAsset = bricksNumbersAsset;
            _bricksColorSettings = bricksColorSettings;
            _effectsSystem = effectsSystem;
        }
        
        public void Init()
        {

        }
        
        public Color GetColorById(int boxColorId)
        {
            return _bricksColorSettings.GetColorById(boxColorId);
        }
        
        public Sprite GetNumberSprite(int num)
        {
            return _bricksNumbersAsset.GetNumberSpriteById(num);
        }
        
        public void AllNodesMove()
        {
            MoveAllNodes().Forget();
            
        }

        private async UniTask MoveAllNodes()
        {
            var brickAnims = new List<UniTask>();
            foreach (var item in _callsViews)
            {
                brickAnims.Add(item.Move(new Vector2( XOffset(item.X), YOffset(item.Y))));
            }
            await UniTask.WhenAll(brickAnims);

            OnFinishFall?.Invoke();
        }

        public int CreateNode(Node node)
        {
            var newInst = GetMapObj(node.BlockType);
            var pos = new Vector2( XOffset(node.X),  YOffset(node.Y));
            newInst.SetPos(pos);
            newInst.SetNode(node);
            newInst.UpdateView();
            return newInst.InstId;
        }
        
        private CallBaseView GetMapObj(Node.NodeType nodeBlockType)
        {
            var freeBrick = _callsViews.Find(x => x.BlockType == nodeBlockType && !x.IsBusy);
            if (freeBrick == null)
                freeBrick = InstanceCallView(nodeBlockType);
            
            freeBrick.SetBusy(true);
            return freeBrick;
        }
        
        private CallBaseView InstanceCallView(Node.NodeType nodeBlockType)
        {
            var instPref = _callsInstPrefs.Find(x => x.BlockType == nodeBlockType);
            var freeBrick = Instantiate(instPref, -Vector3.one, Quaternion.identity);
            if (nodeBlockType == Node.NodeType.Bonus)
                freeBrick.gameObject.name = "bonus_ball";
            freeBrick.Init(this);
            _callsViews.Add(freeBrick);
            return freeBrick;
        }

        public void CollisionBrick(Node node)
        {
            var callView = _callsViews.Find(x => x.InstId == node.Id);
            callView.UpdateView();
            
            var brick = callView as Brick;
            _effectsSystem.CollisionBrick(brick.Pos, brick.Color);
        }
        
        public async UniTask DestroyAllWithAnimate(List<Node> fieldNodes)
        {
            foreach (var fieldNode in fieldNodes)
            {
                DestroyCallView(fieldNode);
                await UniTask.Delay(100);
            }
        }
        
        public void DestroyCallView(Node node)
        {
            var brick = _callsViews.Find(x => x.InstId == node.Id);
            _callsViews.Remove(brick);
            
            if(node.BlockType == Node.NodeType.Brick)
                _effectsSystem.RiseDestroyBrickFX(brick.Pos);
            
            if(node.BlockType == Node.NodeType.Bonus)
                _effectsSystem.RiseDestroyBonusBallFX(brick.Pos);
            
            Destroy(brick.gameObject);
        }
        
        public void RiseUserBallExplosion(Vector2 pos)
        {
            _effectsSystem.RiseUserBallExplosionFX(pos);
        }
        
        private float XOffset(int xCoord)
        {
            return (xCoord * _xOffset) + _startXOffset;
        }
        
        private float YOffset(int yCoord)
        {
            return (yCoord * _yOffset) + _startYOffset;
        }
        
        private void OnDestroy()
        {
            OnFinishFall = null;
        }
    }
}
