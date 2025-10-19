using UnityEngine;

public abstract class StateBase : ScriptableObject
{
    public virtual void OnEnterState() { }
    public virtual void OnUpdateState() { }
    public virtual void OnExitState() { }
}
