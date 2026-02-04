using UnityEngine;

public class BrainrotWorldIdleState : BrainrotBaseState
{
    public BrainrotWorldIdleState(BrainrotStateMachine sm) : base(sm) { }

    public override void OnEnter()
    {
        brainrot.Lifetime.Resume();
        OnView();
    }

    public override void OnUpdate()
    {
        brainrot.Lifetime.Tick(Time.deltaTime);

        if (brainrot.Lifetime.IsExpired)
        {
            brainrot.View.ShowLifeTime(false);
            brainrot.HandleLifeTimeExpired();
        }
    }

    public override void OnView()
    {
        base.OnView();

        brainrot.View.ShowModelView(true);
        brainrot.View.ShowLifeTime(true);
        brainrot.View.ShowStrength(true);
        brainrot.View.ShowMoneyPerSecond(false);
    }
}
