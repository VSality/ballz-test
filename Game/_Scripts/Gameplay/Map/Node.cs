
using UnityEngine;
namespace Game.Gameplay.Map
{
    public class Node
    {
        public enum NodeType
        {
            Brick, Bonus
        }
        
        public int Id { get; protected set; }
        public NodeType BlockType { get; protected set; }
        public int X { get; private set; }
        public int Y { get; private set; }

        public Node(int x, int y)
        {
            X = x;
            Y = y;
        }
        
        public void SetViewId(int viewId)
        {
            Id = viewId;
        }

        public void Move(int newX, int newY)
        {
            X = newX;
            Y = newY;
        }
    }
}
