using UnityEngine;

public class PlayerClimbState : PlayerBaseState
{
    private ClimbInfo climbInfo;

    public PlayerClimbState(PlayerStateMachine sm) : base(sm) { }

    public void SetClimbInfo(ClimbInfo info)
    {
        climbInfo = info;
    }

    public override void OnEnter()
    {
        animator.SetBool(IsClimb, true);
        animator.SetBool(IsJump, false);
        animator.SetBool(IsMove, false);
        
        player.ResetVerticalVelocity();
        
        // Vector3 snapPos = climbInfo.enterPoint;
        // snapPos.y = player.transform.position.y;
        //
        // player.CharacterController.enabled = false;
        // player.transform.position = snapPos;
        player.transform.rotation = Quaternion.LookRotation(climbInfo.ladderForward);
        // player.CharacterController.enabled = true;
    }
    
    public override void OnUpdate()
    {
        Vector2 move = player.Input.Move;
        
        player.TickClimb(climbInfo.ladderUp, move.y);

        if (move.y < 0f)
        {
            if (player.Grounded)
            {
                if(move.sqrMagnitude > 0.01f)
                {
                    sm.ChangeState(sm.RunState);
                    return;
                }
                else
                {
                    sm.ChangeState(sm.IdleState);
                    return;
                }
            }
            else
            {
                sm.ChangeState(sm.FallState);
                return; 
            }
        }
        
        if (!IsStillOnLadder())
        {
            sm.ChangeState(sm.RunState);
            return;
        }
    }

    private bool IsStillOnLadder()
    {
        return Physics.Raycast(
            player.transform.position,
            climbInfo.ladderForward,
            0.4f,
            LayerMask.GetMask("Ladder"),
            QueryTriggerInteraction.Ignore
        );
    }

    public override void OnExit()
    {
        animator.SetBool(IsClimb, false);
    }
}