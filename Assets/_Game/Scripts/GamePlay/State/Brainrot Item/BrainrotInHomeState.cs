using UnityEngine;

public class BrainrotInHomeState : BrainrotBaseState
{
    public BrainrotInHomeState(BrainrotStateMachine sm) : base(sm) { }

    public override void OnEnter()
    {
        brainrot.Lifetime.Pause();
        brainrot.Money.Reset();

        OnView();
    }

    public override void OnUpdate()
    {
        if (!brainrot.Ownership.IsPlayerHome)
            return;

        brainrot.Money.Tick(Time.deltaTime);
    }

    public override void OnExit()
    {
        brainrot.Money.Reset();
        brainrot.Lifetime.Resume();
    }

    public override void OnView()
    {
        base.OnView();

        brainrot.View.ShowModelView(true);
        brainrot.View.ShowMoneyPerSecond(true);
        brainrot.View.ShowLifeTime(false);
        brainrot.View.ShowStrength(false);
    }
}
