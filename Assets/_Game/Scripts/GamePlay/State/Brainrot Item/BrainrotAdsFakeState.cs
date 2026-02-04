using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BrainrotAdsFakeState : BrainrotBaseState
{
    public BrainrotAdsFakeState(BrainrotStateMachine sm) : base(sm)
    {
    }

    public override void OnEnter()
    {
        brainrot.Lifetime.Pause();
        OnView();
    }

    public override void OnExit()
    {
        base.OnExit();
    }

    public override void OnView()
    {
        brainrot.View.ShowModelView(true);
        brainrot.View.ShowLifeTime(false);
        brainrot.View.ShowStrength(false);
        brainrot.View.ShowMoneyPerSecond(false);
    }
}
