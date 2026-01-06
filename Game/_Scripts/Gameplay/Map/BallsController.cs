using System;
using System.Collections;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Cysharp.Threading.Tasks;
using Game.Gameplay.Map;
using Game.Gameplay.Map.Views;
using Game.Gameplay.SO;
using Game.Infrastructure.Services.Input;
using UnityEngine;
using VContainer;
using VContainer.Unity;

namespace Game.Gameplay
{
    public class BallsController : IDisposable, ITickable
    {
        public event Action OnMatchStepStart;
        
        private List<MoveBall> _ballsPool = new ();
        private bool _isActive;
        private bool _isMouseDown;
        private Vector3 _aimDir;
        private int _frastBlockPos;
        private int _ballsInStart;
        private Vector2 _startAimPos;
        
        private CancellationTokenSource _cancellationTokenSource;
        private IInputSystem _inputSystem;
        private BallsView _ballsView;
        private Camera _camera;
        private ICollisionHandler _collisionHandler;
        
        private int _userBalls;
        private const int _frastrumPercentLimit = 15;
        private const float _timeBetweenUserBallEmit = 0.2f;
        private readonly Vector2 _angleAimTouchLimit = new (10f, 170f);


        [Inject]
        public BallsController(IInputSystem inputSystem, BallsView ballsView, Camera camera)
        {
            _camera = camera;
            _ballsView = ballsView;
            _inputSystem = inputSystem;
        }
        
        public void SetCollisionLogic(ICollisionHandler collisionHandler) =>
            _collisionHandler = collisionHandler;
        
        public void Init()
        {
            _ballsView.Init();
            
            _inputSystem.OnTouchDown += OnTouchDown;
            _inputSystem.OnTouchUp += OnTouchUp;
            
            _frastBlockPos = Screen.height - ((Screen.height * _frastrumPercentLimit) / 100);
            _cancellationTokenSource = new CancellationTokenSource();

            Reset();
        }
        
        public void Reset()
        {
            _isActive = false;
            _isMouseDown = false;
            ClearBalls();
        }

        public void ClearBalls()
        {
            foreach (var move in _ballsPool)
            {
                move.Reset();
                move.ToPool();
            }
        }
        
        private void OnTouchDown(Vector2 mousePos)
        {
            if (!_isActive)
                return;

            if (mousePos.y > _frastBlockPos)
                return;
            
            _isMouseDown = true;
        }
        
        private void OnTouchUp(Vector2 mousePos)
        {
            if(!_isMouseDown)
                return;
            
            _isMouseDown = false;
            _ballsView.ClearBallsDecor();

            if (!IsAngleAccept(mousePos))
                return;
            
            GenerateBallsAtTimer(_userBalls, _cancellationTokenSource.Token).Forget();
            SetActiveAim(false);
            
            OnMatchStepStart?.Invoke();
        }

        void ITickable.Tick()
        {
            if (_isMouseDown)
            {
                if (!IsAngleAccept(_inputSystem.GetPosition()))
                    return;

                _ballsView.GenerateAim(_startAimPos, _aimDir);
            }
        }

        private bool IsAngleAccept(Vector2 mousePos)
        {
            Vector3 worldPoint = _camera.ScreenToWorldPoint(mousePos);
            worldPoint.z = 0;

            float angle = Vector2.Angle(worldPoint - (Vector3)_startAimPos, -Vector2.right);
            if (worldPoint.y < _startAimPos.y || angle < _angleAimTouchLimit.x || angle > _angleAimTouchLimit.y)
                return false;

            _aimDir = worldPoint - (Vector3)_startAimPos;
            _aimDir.Normalize();
            return true;
        }

        private async UniTaskVoid GenerateBallsAtTimer(int userBalls, CancellationToken token)
        {
            _ballsInStart = userBalls;

            var timeSpawn = TimeSpan.FromSeconds(_timeBetweenUserBallEmit);
            for (int i = 0; i < _ballsInStart; i++)
            {
                if(token.IsCancellationRequested)
                    return;
                
                var ball = GetFreeBall();
                ball.SetPos(_startAimPos);
                ball.SetDirection(_aimDir);
                
                await UniTask.Delay(timeSpawn, ignoreTimeScale: false, cancellationToken: token);
            }
            
            _ballsInStart = 0;
            _aimDir = Vector3.zero;
   
            _ballsView.StartPointDecor.gameObject.SetActive(false);
        }
        
        private MoveBall GetFreeBall()
        {
            var freeBall = _ballsPool.Find(x => !x.IsBusy);
            if (freeBall == null)
            {
                freeBall = UnityEngine.Object.Instantiate(_ballsView.BallMovePref);
                freeBall.Init(_collisionHandler);
                _ballsPool.Add(freeBall);
            }

            freeBall.IsBusy = true;
            return freeBall;
        }

        public void StartUserTurn(int userBalls, Vector2 startAimPos)
        {
            _userBalls = userBalls;
            _startAimPos = startAimPos;
            _ballsView.StartPointDecor.position = _startAimPos;
            SetActiveAim(true);
        }
        
        private void SetActiveAim(bool isStatus)
        {
            _isActive = isStatus;
            _ballsView.StartPointDecor.gameObject.SetActive(isStatus);
        }
        
        public void Dispose()
        {
            if (_inputSystem != null)
                _inputSystem.OnTouchDown -= OnTouchDown;

            if (_inputSystem != null)
                _inputSystem.OnTouchUp -= OnTouchUp;
            
            _cancellationTokenSource?.Dispose();
        }
    }
}
