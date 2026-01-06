namespace Game.Gameplay.StateMachine
{
    public interface IGPState
    {
        public void Enter();
        public void Execute();
        public void Exit();
    }
}