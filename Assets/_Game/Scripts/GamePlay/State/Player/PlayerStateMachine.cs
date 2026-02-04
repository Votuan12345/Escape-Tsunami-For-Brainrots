using UnityEngine;
using Game.Player;

public class PlayerStateMachine : StateMachine
{
    // locomotion
    public readonly PlayerIdleState IdleState;
    public readonly PlayerRunState RunState;
    public readonly PlayerJumpState JumpState;
    public readonly PlayerFallState FallState;
    public readonly PlayerHitState HitState;
    public readonly PlayerClimbState ClimbState;
    
    public readonly PlayerController player;
    public readonly Animator animator;

    public PlayerStateMachine(PlayerController player, Animator animator)
    {
        this.player = player;
        this.animator = animator;

        IdleState = new PlayerIdleState(this);
        RunState = new PlayerRunState(this);
        JumpState = new PlayerJumpState(this);
        FallState = new PlayerFallState(this);
        HitState = new PlayerHitState(this);
        ClimbState = new PlayerClimbState(this);
    }
}
