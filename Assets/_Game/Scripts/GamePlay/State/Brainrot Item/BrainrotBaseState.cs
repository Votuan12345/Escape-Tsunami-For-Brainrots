using UnityEngine;

public abstract class BrainrotBaseState : IState
{
    protected BrainrotStateMachine sm;
    protected BrainrotController brainrot;
    protected Animator animator;

    protected BrainrotBaseState(BrainrotStateMachine sm)
    {
        this.sm = sm;
        this.brainrot = sm.brainrot;
        this.animator = sm.animator;
    }

    public virtual void OnEnter() { }
    public virtual void OnUpdate() { }
    public virtual void OnFixedUpdate() { }
    public virtual void OnExit() { }

    public virtual void OnView() { }
}
