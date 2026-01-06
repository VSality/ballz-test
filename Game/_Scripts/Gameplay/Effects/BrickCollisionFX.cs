using UnityEngine;

namespace Game.Gameplay.Effects
{
    public class BrickCollisionFX : MonoBehaviour 
    {
        [SerializeField] private Animator _animator;
        [SerializeField] private SpriteRenderer _spr;
        private readonly int _active = Animator.StringToHash("active");

        public bool IsAlive { get; private set; }

        public void SetColor(Color clr) =>
            _spr.color = clr;

        public void FinishAnim()
        {
            _spr.enabled = false;
            IsAlive = false;
        }

        public void Play()
        {
            IsAlive = true;
            _spr.enabled = true;
            _animator.SetTrigger(_active);
        }
    }
}
