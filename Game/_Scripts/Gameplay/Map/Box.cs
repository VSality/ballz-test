
namespace Game.Gameplay.Map
{
    public class Box : Node
    {
        public int Points { get; private set; }
        public int ColorId { get; private set; }

        public Box(int x, int y, int points, int colorId) : base(x, y)
        {
            Points = points;
            BlockType = NodeType.Brick;
            ColorId = colorId;
        }
        
        public void SetColorId(int calcColorId) =>
            ColorId = calcColorId;
        
        public void ReducePoints(int val)
        {
            Points -= val;
        }
    }
}
