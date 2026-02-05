using UnityEngine;

public class BrainrotStateMachine : StateMachine
{
    public readonly BrainrotController brainrot;
    public readonly Animator Animator;

    public readonly BrainrotWorldIdleState WorldIdleState;
    public readonly BrainrotCarriedState CarriedState;
    public readonly BrainrotInHomeState InHomeState;
    public readonly BrainrotDroppedState DroppedState;
    public readonly BrainrotSecuredState SecuredState;
    public readonly BrainrotAdsFakeState AdsFakeState;
    public readonly BrainrotAdsCarried AdsCarriedState;
    
    public BrainrotStateMachine(BrainrotController brainrot, Animator animator)
    {
        this.brainrot = brainrot;
        this.Animator = animator;

        WorldIdleState = new BrainrotWorldIdleState(this);
        CarriedState = new BrainrotCarriedState(this);
        InHomeState = new BrainrotInHomeState(this);
        DroppedState = new BrainrotDroppedState(this);
        SecuredState = new BrainrotSecuredState(this);
        AdsFakeState = new BrainrotAdsFakeState(this);
        AdsCarriedState = new BrainrotAdsCarried(this);
    }
}
