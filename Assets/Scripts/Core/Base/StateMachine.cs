using UnityEngine;

public class StateMachine
{
    private State _currentState;

    public void ChangeState(State newState)
    {
        _currentState?.OnExit();
        _currentState = newState;
        _currentState?.OnEnter();
    }

    public void Update()
    {
        _currentState?.OnUpdate();
    }
}