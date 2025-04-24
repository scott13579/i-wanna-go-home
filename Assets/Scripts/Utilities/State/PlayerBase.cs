using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerBase : MonoBehaviour
{
    public StateMachine StateMachine { get; private set; }

    protected virtual void Awake()
    {
        StateMachine = new StateMachine();
    }

    protected virtual void Start()
    {
        StateMachine.ChangeState(new PlayerIdleState(this));
    }

    protected virtual void Update()
    {
        StateMachine.Update();
    }

    public virtual void Move() { }
    public virtual void Attack() { }
    public virtual void TakeDamage(float amount) { }
}
