using System;
using UnityEngine;

namespace Game.Infrastructure.Services.Input
{
    public interface IInputSystem
    {
        public event Action<Vector2> OnTouchDown; 
        public event Action<Vector2> OnTouchUp; 
        
        public void Init();
        public Vector2 GetPosition();
    }
}
