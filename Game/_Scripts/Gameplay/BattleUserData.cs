using System;
namespace Game.Gameplay
{
    public interface IReadBattleUserData
    {
        public int Score { get; }
    }
    
    public class BattleUserData : IReadBattleUserData
    {
        public int Score { get; private set; }
        public event Action<int> OnScoreChange;
        
        public void AddScore(int add)
        {
            Score += add;
            OnScoreChange?.Invoke(Score);
        }

        public void ResetToDefault()
        {
            Score = 0;
        }
        
    }
    
   
}
