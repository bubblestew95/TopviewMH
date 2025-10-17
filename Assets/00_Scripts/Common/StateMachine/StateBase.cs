using UnityEngine;

public abstract class StateBase
{
    public abstract void OnEnterState();
    public abstract void OnUpdateState();
    public abstract void OnExitState();
}
