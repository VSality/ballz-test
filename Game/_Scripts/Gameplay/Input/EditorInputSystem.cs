using System;
using Game.Infrastructure.Services.Input;
using UnityEngine;
using VContainer.Unity;

namespace Game.Gameplay.Input
{
    public class EditorInputSystem : IInputSystem, ITickable
    {
        public event Action<Vector2> OnTouchDown;
        public event Action<Vector2> OnTouchUp;


        public void Init()
        {
            
        }
        
        public Vector2 GetPosition()
        {
            return UnityEngine.Input.mousePosition;
        }

        void ITickable.Tick()
        {
            if (UnityEngine.Input.GetMouseButtonDown(0))
            {
                OnTouchDown?.Invoke(UnityEngine.Input.mousePosition);
                return;
            }

            if (UnityEngine.Input.GetMouseButtonUp(0))
            {
                OnTouchUp?.Invoke(UnityEngine.Input.mousePosition);
                return;
            }
        }
    }
}