using UnityEngine;

public class PlayerJumpState : PlayerBaseState
{
    public PlayerJumpState(PlayerStateMachine sm) : base(sm)
    {
    }

    public override void OnEnter()
    {
        base.OnEnter();
        animator.SetBool(IsJump, true);
        animator.SetBool(IsMove, false);
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxJump);

        player.SmokeEffect.SetActive(false);
    }

    public override void OnUpdate()
    {
        base.OnUpdate(); 
        player.TickJump(true);
        player.TickGravity();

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
        
        player.TickMove(move, false, player.Input.AnalogMovement);

        if (player.VerticalVelocity < 0 && !player.Grounded)
        {
            sm.ChangeState(sm.FallState);
            return;
        }
    }

    public override void OnExit()
    {
        player.SmokeEffect.SetActive(true);
        base.OnExit();
    }
}
