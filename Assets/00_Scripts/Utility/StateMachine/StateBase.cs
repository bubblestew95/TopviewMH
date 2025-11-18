using UnityEngine;

namespace TopviewMH.Utility.StateMachine
{
    public abstract class StateBase<T> : ScriptableObject where T : System.Enum
    {
        protected StateMachineBase<T> stateMachine = null;

        public StateMachineBase<T> StateMachine
        {
            get { return stateMachine; }
            set { stateMachine = value; }
        }

        public virtual void OnEnterState() { }
        public virtual void OnUpdateState() { }
        public virtual void OnFixedUpdateState() { }
        public virtual void OnExitState() { }
    }
}

