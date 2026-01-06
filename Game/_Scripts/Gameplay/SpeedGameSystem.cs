using UnityEngine;

namespace Game.Gameplay
{
    public class SpeedGameSystem
    {
        public void SetSpeedUp(bool isActive)
        {
            Time.timeScale = isActive ? 2 : 1;
        }
        
    }
}
