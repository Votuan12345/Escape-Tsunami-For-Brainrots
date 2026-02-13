using UnityEngine;

public class PlayerFallState : PlayerBaseState
{
    public PlayerFallState(PlayerStateMachine sm) : base(sm)
    {
    }

    public override void OnEnter()
    {
        base.OnEnter();
        animator.SetBool(IsMove, false);
    }

    public override void OnUpdate()
    {
        base.OnUpdate();
        player.TickGravity();
        player.TickMove(
            player.Input.Move,
            false,
            player.Input.AnalogMovement
        );

        Vector2 move = player.Input.Move;
        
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
        
        if (player.Grounded)
        {
            if(move.sqrMagnitude > 0.01f)
            {
                sm.ChangeState(sm.RunState);
            }
            else sm.ChangeState(sm.IdleState);

            return;
        }
    }

    public override void OnExit()
    {
        base.OnExit();
        animator.SetBool(IsJump, false);
    }
}
