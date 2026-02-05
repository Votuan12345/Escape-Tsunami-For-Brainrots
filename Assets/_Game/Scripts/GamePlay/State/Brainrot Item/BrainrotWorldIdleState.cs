using UnityEngine;

public class BrainrotWorldIdleState : BrainrotBaseState
{
    public BrainrotWorldIdleState(BrainrotStateMachine sm) : base(sm)
    {
    }

    public override void OnEnter()
    {
        if (!brainrot.IsBrainrotAds)
        {
            brainrot.Lifetime.Resume();
        }
        else brainrot.Lifetime.Pause(); 
        
        OnView();
    }

    // ReSharper disable Unity.PerformanceAnalysis
    public override void OnUpdate()
    {
        if (brainrot.IsBrainrotAds) return;
        
        brainrot.Lifetime.Tick(Time.deltaTime);

        if (brainrot.Lifetime.IsExpired)
        {
            brainrot.View.ShowLifeTime(false);
            brainrot.HandleLifeTimeExpired();
        }
    }

    // ReSharper disable Unity.PerformanceAnalysis
    public override void OnView()
    {
        base.OnView();

        brainrot.View.ShowModelView(true);
        brainrot.View.ShowLifeTime(!brainrot.IsBrainrotAds);
        brainrot.View.ShowStrength(true);
        brainrot.View.ShowMoneyPerSecond(false);
    }
}