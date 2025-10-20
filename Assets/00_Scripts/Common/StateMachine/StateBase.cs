using UnityEngine;

public abstract class StateBase<T> : ScriptableObject where T : System.Enum
{
    private StateMachineBase<T> _stateMachine = null;

    public StateMachineBase<T> StateMachine
    {
        get { return _stateMachine; }
        set { _stateMachine = value; }
    }

    public virtual void OnEnterState() { }
    public virtual void OnUpdateState() { }
    public virtual void OnExitState() { }
}
