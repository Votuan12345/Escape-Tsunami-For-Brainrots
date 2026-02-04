using UnityEngine;

public class BrainrotStateMachine : StateMachine
{
    public readonly BrainrotController brainrot;
    public readonly Animator animator;

    public BrainrotWorldIdleState WorldIdleState;
    public BrainrotCarriedState CarriedState;
    public BrainrotInHomeState InHomeState;
    public BrainrotDroppedState DroppedState;
    public BrainrotSecuredState SecuredState;
    public BrainrotAdsFakeState AdsFakeState;

    public BrainrotStateMachine(BrainrotController brainrot, Animator animator)
    {
        this.brainrot = brainrot;
        this.animator = animator;

        WorldIdleState = new BrainrotWorldIdleState(this);
        CarriedState = new BrainrotCarriedState(this);
        InHomeState = new BrainrotInHomeState(this);
        DroppedState = new BrainrotDroppedState(this);
        SecuredState = new BrainrotSecuredState(this);
        AdsFakeState = new BrainrotAdsFakeState(this);
    }
}
