using UnityEngine;

public class BrainrotDroppedState : BrainrotBaseState
{
    public BrainrotDroppedState(BrainrotStateMachine sm) : base(sm) { }

    public override void OnEnter()
    {
        base.OnEnter();
        sm.ChangeState(sm.WorldIdleState);
    }
}
