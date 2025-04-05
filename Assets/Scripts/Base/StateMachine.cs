namespace Base {
    public class StateMachine {
        private BaseState currentState;

        public void ChangeState(BaseState newState)
        {
            currentState?.Exit();
            currentState = newState;
            currentState.Enter();
        }

        public void Update()
        {
            currentState?.Update();
        }
    }
}
