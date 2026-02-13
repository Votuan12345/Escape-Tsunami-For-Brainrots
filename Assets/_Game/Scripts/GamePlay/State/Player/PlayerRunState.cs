using UnityEngine;

public class PlayerRunState : PlayerBaseState
{
    public PlayerRunState(PlayerStateMachine sm) : base(sm) { }

    public override void OnEnter()
    {
        animator.SetBool(IsMove, true);
        animator.SetBool(IsJump, false);
    }

    public override void OnUpdate()
    {
        base.OnUpdate();
        player.TickJump(false);
        player.TickGravity();

        Vector2 move = player.Input.Move;

        player.TickMove(move, player.Input.Sprint, player.Input.AnalogMovement);

        if (!player.Grounded)
        {
            sm.ChangeState(sm.FallState);
            return;
        }

        if (player.Input.Jump)
        {
            sm.ChangeState(sm.JumpState);
            return;
        }

        if (player.CheckAutoJump(out _))
        {
            sm.ChangeState(sm.JumpState);
            return;
        }
        
        // if (move.y > 0.1f)
        // {
        //     if (player.ClimbDetector.TryDetectClimb(
        //             player.transform,
        //             out var info))
        //     {
        //         sm.ClimbState.SetClimbInfo(info);
        //         sm.ChangeState(sm.ClimbState);
        //         return;
        //     }
        // }
        
        if (move.sqrMagnitude <= 0.01f)
        {
            sm.ChangeState(sm.IdleState);
            return;
        }
    }

    public override void OnExit()
    {
        animator.SetBool(IsMove, false);
    }
}
