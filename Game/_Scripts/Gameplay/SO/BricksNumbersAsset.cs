using System.Collections.Generic;
using UnityEngine;

namespace Game.Gameplay.SO
{
    [CreateAssetMenu(fileName = "BricksNumbersAsset", menuName = "Gameplay/BricksNumbersAsset", order = 1)]
    public class BricksNumbersAsset : ScriptableObject
    {
        [SerializeField] private List<Sprite> _numbersSprites = new ();
        
        public Sprite GetNumberSpriteById(int num)
        {
            if (num >= _numbersSprites.Count)
                return null;
            return _numbersSprites[num];
        }
    }
}
