using System.Collections.Generic;
using UnityEngine;

namespace Game.Gameplay.Map.Views
{
    public class Brick : CallBaseView
    {
        [SerializeField] private List<SpriteRenderer> _numbers;
    
        public override Node.NodeType BlockType => Node.NodeType.Brick;
        public Color Color { get; private set; }

        private SpriteRenderer _spr;
        private Box _box;
        
        private Dictionary<int, List<Vector2>> _mapNumsPos = new ()
        {
            { 1, new List<Vector2>() { new (0f, 0) } },
            { 2, new List<Vector2>() { new (-0.1f, 0), new (0.1f, 0) } },
            { 3, new List<Vector2>() { new (-0.22f, 0), new (0f, 0), new (0.22f, 0) } }
        };


        public override void Init(MapView mapView)
        {
            base.Init(mapView);
            _spr = GetComponent<SpriteRenderer>();
        }
    
        protected override Node GetNode() => _box;
        
        public override void SetNode(Node node) => 
            _box = node as Box;

        public override void UpdateView()
        {
            base.UpdateView();
            SetColorBrick(_mapView.GetColorById(_box.ColorId));
            SetNumber(_box.Points);
        }
        
        private void SetColorBrick(Color _clr)
        {
            Color = _clr;
            _spr.color = _clr;
        }

        private void SetNumber(int num)
        {
            if (num > 999 || num < 0)
                return;

            _numbers.ForEach(x => x.enabled = false);
            string strNum = num.ToString();
            for (int i = 0; i < strNum.Length; i++)
            {
                int digit = -1;
                int.TryParse(strNum[i].ToString(), out digit);
                if(digit == -1)
                    continue;

                _numbers[i].transform.localPosition = _mapNumsPos[strNum.Length][i];
                _numbers[i].enabled = true;
                _numbers[i].sprite = _mapView.GetNumberSprite(digit);
            }
        }
    }
}
