using System;
using Game.Gameplay.StateMachine;
using UnityEngine;
using UnityEngine.UI;

namespace Game.Gameplay.UI.Hud
{
    public class HudView : MonoBehaviour
    {
        [SerializeField] private Text _score;
        [SerializeField] private Text _bestScore;
        [SerializeField] private Button _speedUpBtn;

        public event Action OnPauseBtnClick; 
        public event Action OnSpeedUpBtnPress; 
        public event Action OnSpeedUpBtnUp; 

        public void Init()
        {
        
        }

        public void OnBattleStateChange(IGPState currState)
        {
            _speedUpBtn.interactable = false;
            if(currState is UserTurnBState)
                _speedUpBtn.interactable = true;
        }
    
        public void OnScoreChange(int score)
        {
            _score.text = score.ToString();
        }
        
        public void OnBestScoreChange(int bestScore)
        {
            _bestScore.text = bestScore.ToString();
        }

        public void PauseBtnClick() =>
            OnPauseBtnClick?.Invoke();

        public void SpeedUpBtnPress() =>
            OnSpeedUpBtnPress.Invoke();
        
        public void SpeedUpBtnUp() => 
            OnSpeedUpBtnUp.Invoke();
        
    }
}
