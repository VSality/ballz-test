
namespace Game.Gameplay.Map
{
    public class Ball : Node
    {
        public Ball(int x, int y) : base(x, y)
        {
            BlockType = NodeType.Bonus;
        }
       
    }
}
