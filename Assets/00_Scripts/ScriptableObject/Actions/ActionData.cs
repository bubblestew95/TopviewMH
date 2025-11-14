using UnityEngine;

public abstract class ActionData : ScriptableObject
{
    public string actionName;

    public abstract void PerformAction(GameObject owner);
}
