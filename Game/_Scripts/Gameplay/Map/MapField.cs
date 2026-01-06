using System;
using System.Collections.Generic;
using System.Linq;
using Cysharp.Threading.Tasks;
using Game.Gameplay.Map.Views;
using UnityEngine;
using VContainer;
using Random = UnityEngine.Random;

namespace Game.Gameplay.Map
{
    public class MapField
    {
        public event Action OnFinishFall;
        
        private readonly int _maxX = 7;
        private readonly int _maxY = 9;
        
        private readonly List<Node> _fieldNodes = new ();
        private readonly MapView _mapView;
        private readonly IReadBattleUserData _readBattleUserData;
        private BehaviourLogic _behaviourLogic;
        private BallsController _ballsController;

        [Inject]
        public MapField( MapView mapView, IReadBattleUserData readBattleUserData, BallsController ballsController)
        {
            _ballsController = ballsController;
            _readBattleUserData = readBattleUserData;
            _mapView = mapView;
        }

        public void SetLogic(BehaviourLogic logic) => 
            _behaviourLogic = logic;
        
        public void Init()
        {
            _ballsController.Init();
            _mapView.Init();
            _mapView.OnFinishFall += FinishFall;
        }

        public async UniTask AnimateClearFieldAsync()
        {
            await _mapView.DestroyAllWithAnimate(_fieldNodes);
        }
        
        public void Reset()
        {
            foreach (var fieldNode in _fieldNodes.ToList())
                _fieldNodes.Remove(fieldNode);
        }
        
        public void GenLine()
        {
            bool isBonusInit = false;
            int posXBonus = 0;
            bool isBrickGen = false;
            
            if (IsChanceSuccess(50))
            {
                isBonusInit = true;
                posXBonus = Random.Range(0, _maxX);
            }
            
            int currY = _maxY - 1;
            for (int x = 0; x < _maxX; x++)
            {
                if (isBonusInit && x == posXBonus)
                {
                    var bonus = new Ball(x, currY);
                    CreateViewNode(bonus);
                    _fieldNodes.Add(bonus);
                    continue;
                }
                
                if (IsChanceSuccess(30) || (!isBrickGen && x == _maxX - 1))
                {
                    int initPoints = CalcPoints(_readBattleUserData.Score);
                    
                    var box = new Box(x, currY, initPoints, _behaviourLogic.CalcColorId(initPoints));
                    CreateViewNode(box);
                    _fieldNodes.Add(box);
                    isBrickGen = true;
                }
                   
            }
        }
        
        private int CalcPoints(int initPoints)
        {
            if (IsChanceSuccess(30) && initPoints > 7)
                initPoints *= 2;
            return initPoints;
        }
        
        private bool IsChanceSuccess(int percent)
        {
            return percent >= Random.Range(0, 101);
        }

        private void CreateViewNode(Node bonus)
        {
            int viewId = _mapView.CreateNode(bonus);
            bonus.SetViewId(viewId);
        }

        public void FallStep()
        {
            foreach (var node in _fieldNodes)
            {
                node.Move(node.X, node.Y - 1);
            }
            
            _mapView.AllNodesMove();
        }
        
        public void BrickCollision(int id)
        {
            var node = _fieldNodes.Find(x => x.Id == id);
            var box = node as Box;
            
            box.ReducePoints(1);
            box.SetColorId(_behaviourLogic.CalcColorId(box.Points));
            
            if (box.Points <= 0)
            {
                _mapView.DestroyCallView(box);
                _fieldNodes.Remove(box);
                return;
            }
            
            _mapView.CollisionBrick(box);
        }
        
        public void BonusCollision(int brickInstanceID)
        {
            var node = _fieldNodes.Find(x => x.Id == brickInstanceID);
            var ball = node as Ball;
            _mapView.DestroyCallView(ball);
            _fieldNodes.Remove(ball);
        }
        
        public void RiseUserBallExplosion(Vector2 startAimPos)
        {
            _mapView.RiseUserBallExplosion(startAimPos);
        }
        
        public Node GetMinimalPositionNode()
        {
            return _fieldNodes.Find(x => x.Y == 0);
        }

        private void FinishFall()
        {
            OnFinishFall?.Invoke();
        }
    }
}
