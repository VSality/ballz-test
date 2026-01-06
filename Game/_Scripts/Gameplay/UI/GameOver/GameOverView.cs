using System;
using Game.Gameplay.StateMachine;
using Game.Infrastructure.UI;
using UnityEngine;
using UnityEngine.UI;
namespace Game.Gameplay.UI.GameOver
{
    public class GameOverView : BaseWindowView
    {
        [SerializeField] private Text _score;
        [SerializeField] private Text _bestScore;
        [SerializeField] private Button _speedUpBtn;

        public event Action OnRestartClick; 
        public event Action OnHomeClick; 
        public event Action OnRateUsClick; 
        
        public override void Open()
        {
            base.Open();
        }
    
        public void SetScore(int score)
        {
            _score.text = score.ToString();
        }
        
        public void SetBestScore(int bestScore)
        {
            _bestScore.text = bestScore.ToString();
        }
        
        public void RestartClick() =>
            OnRestartClick?.Invoke();

        public void HomeClick() =>
            OnHomeClick.Invoke();
        
        public void RateUsClick() => 
            OnRateUsClick.Invoke();

        public override void Close()
        {
            base.Close();
        }

    }
}
