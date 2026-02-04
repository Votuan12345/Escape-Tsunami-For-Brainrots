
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

        if (player.Grounded)
        {
            if(player.Input.Move.sqrMagnitude > 0.01f)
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
