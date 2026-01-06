using UnityEngine;
using UnityEngine.Serialization;

namespace Game.Gameplay.SO
{
    [CreateAssetMenu(fileName = "GameSettings", menuName = "Gameplay/GameSettings")]
    public class GameSettings : ScriptableObject
    {
        [SerializeField] private Vector2 startAimAimBallPos;
        [SerializeField] private int _startCountUserBalls;
        
        [Header("Map Settings")]
        [SerializeField] private int _stepForChangeColor;

        public Vector2 StartAimBallPos => startAimAimBallPos;
        public int StartCountUserBalls => _startCountUserBalls;
        public int StepForChangeColor => _stepForChangeColor;
   
    }
}
