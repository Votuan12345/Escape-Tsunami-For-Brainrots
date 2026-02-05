public class BrainrotSecuredState : BrainrotBaseState
{
    public BrainrotSecuredState(BrainrotStateMachine sm) : base(sm) { }

    // ReSharper disable Unity.PerformanceAnalysis
    public override void OnEnter()
    {
        brainrot.Lifetime.Pause();
        brainrot.IsSecured = true;

        brainrot.View.ShowModelView(false);

        brainrot.Events.RaiseSecured();
    }

    public override void OnExit()
    {

    }
}
