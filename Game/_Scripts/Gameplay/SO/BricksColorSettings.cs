using System.Collections.Generic;
using UnityEngine;

namespace Game.Gameplay.SO
{
    [CreateAssetMenu(fileName = "BricksColorSettings", menuName = "Gameplay/BricksColorSettings", order = 1)]
    public class BricksColorSettings : ScriptableObject
    {
        [SerializeField] private List<Color> _colors = new ();
        
        public Color GetColorById(int boxColorId)
        {
            if (boxColorId >= _colors.Count)
                return Color.magenta;
            return _colors[boxColorId];
        }
    }
}
