using UnityEngine;

public class BrainrotAdsCarried : BrainrotBaseState
{
    private const float Delay = 0.1f;
    private float _timer;
    
    public BrainrotAdsCarried(BrainrotStateMachine sm) : base(sm)
    {
    }
    
    // ReSharper disable Unity.PerformanceAnalysis
    public override void OnEnter()
    {
        brainrot.View.ShowModelView(false);
        brainrot.Lifetime.Pause();
        _timer = 0f;
    }

    // ReSharper disable Unity.PerformanceAnalysis
    public override void OnUpdate()
    {
        base.OnUpdate();
        _timer += Time.deltaTime;

        if (_timer > Delay)
        {
            brainrot.FSM.ChangeState(brainrot.FSM.SecuredState);
        }
    }
}