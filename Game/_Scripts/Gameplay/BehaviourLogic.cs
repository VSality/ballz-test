using System;
using Cysharp.Threading.Tasks;
using Game.Gameplay.Map;
using Game.Gameplay.SO;
using UnityEngine;
using VContainer;

namespace Game.Gameplay
{
    public class BehaviourLogic : IDisposable
    {
        public event Action OnUserTurnFinish; 

        private Vector2 _startAimPos;
        private bool _isNewStartPointDetect;
        
        private int _ballsInStart;
        private int _ballsInBattle;
        private int _userBalls;
        private int _stepForChangeColor;
        
        private readonly BallsController _ballsController;
        private GameSettings _gameSettings;
        private MapField _mapField;


        [Inject]
        public BehaviourLogic(BallsController ballsController, MapField mapField, GameSettings gameSettings)
        {
            _gameSettings = gameSettings;
            _mapField = mapField;
            _mapField.SetLogic(this);
            _ballsController = ballsController;
           
            var mapCollisionHandler = new MapCollisionHandler(this);
            _ballsController.SetCollisionLogic(mapCollisionHandler);
        }

        public void Init()
        {
            _mapField.Init();
            _ballsController.Init();

            _ballsController.OnMatchStepStart += OnMatchStepStart;

            ResetAsync().Forget();
        }

        public async UniTask ResetAsync()
        {
            await _mapField.AnimateClearFieldAsync();
            
            _startAimPos = _gameSettings.StartAimBallPos;
            _userBalls = _gameSettings.StartCountUserBalls;
            _stepForChangeColor = _gameSettings.StepForChangeColor;
            
            _mapField.Reset();
            _ballsController.Reset();
        }
        
        public void WallCollision(Collider2D collider, MoveBall ball)
        {
            ball.Reflect();
        }
        
        public void BrickCollision(Collider2D collider, MoveBall ball)
        {
            _mapField.BrickCollision(collider.gameObject.GetHashCode());
            ball.Reflect();
        }
        
        public void BonusCollision(Collider2D collider, MoveBall ball)
        {
            _userBalls++;
            _mapField.BonusCollision(collider.gameObject.GetHashCode());
            ball.ContinueMove();
        }
        
        public void ShelfCollision(Collider2D collider, MoveBall ball)
        {
            _ballsInBattle--;
            if (!_isNewStartPointDetect)
                _startAimPos = new Vector2(ball.transform.position.x, _startAimPos.y);
                
            ball.Catch(_startAimPos);
                
            _isNewStartPointDetect = true;
                
            if (IsMatchStepFinish())
            {
                _ballsController.ClearBalls();
                OnUserTurnFinish?.Invoke();
            }
        }
        
        public void StartUserTurn()
        {
            _ballsController.StartUserTurn(_userBalls, _startAimPos);
        }
        
        public int CalcColorId(int brickHp)
        {
            return Mathf.Clamp(brickHp / _stepForChangeColor, 0, 9);
        }
        
        public bool ChackGameOver()
        {
            var node = _mapField.GetMinimalPositionNode();
            if (node != null)
            {
                _mapField.RiseUserBallExplosion(_startAimPos);
                return true;
            }

            return false;
        }
        
        private void OnMatchStepStart()
        {
            _isNewStartPointDetect = false;
            _ballsInBattle = _userBalls;
        }
        
        private bool IsMatchStepFinish()
        {
            return _ballsInBattle <= 0;
        }
        
        public void Dispose()
        {
            _ballsController.OnMatchStepStart -= OnMatchStepStart;
        }
    }
}
