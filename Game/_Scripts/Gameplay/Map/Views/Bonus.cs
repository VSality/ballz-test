
namespace Game.Gameplay.Map.Views
{
    public class Bonus : CallBaseView
    {
        public override Node.NodeType BlockType => Node.NodeType.Bonus;
        private Node _ball;
    
        protected override Node GetNode() => _ball;
    
        public override void SetNode(Node node) =>
            _ball = node as Ball;
    
    }
}
