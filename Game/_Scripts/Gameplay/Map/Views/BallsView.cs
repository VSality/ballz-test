using System.Collections.Generic;
using UnityEngine;

namespace Game.Gameplay.Map.Views
{
    public class BallsView : MonoBehaviour
    {
        [SerializeField] private Transform _starPoint;
        [SerializeField] private Transform _startBallDecoration;
        [SerializeField] private Transform _ballDecorPref;
        [SerializeField] private MoveBall _ballMovePref;
        
        public MoveBall BallMovePref => _ballMovePref;
        public Transform StartPointDecor => _startBallDecoration;
        
        private List<Transform> _ballsDecorations = new (10);
        
        public void Init()
        {
            for (int i = 0; i < 10; i++)
            {
                _ballsDecorations.Add(Instantiate(_ballDecorPref));
            }
        }

        public void ClearBallsDecor()
        {
            foreach (var pair in _ballsDecorations)
                pair.position = new Vector3(-10, 0, 0);
            
        }
        public void GenerateAim(Vector3 startPoint, Vector3 aimDir)
        {
            for (int i = 1; i < _ballsDecorations.Count; i++)
            {
                _ballsDecorations[i - 1].position = startPoint + (aimDir * (i * 0.5f));
            }
        }
       
    }
}
