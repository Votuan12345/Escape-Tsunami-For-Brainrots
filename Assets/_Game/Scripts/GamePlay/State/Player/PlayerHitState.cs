public class PlayerHitState : PlayerBaseState
{
    private bool hasLeftGround;
    private bool isEndHit;
    public PlayerHitState(PlayerStateMachine sm) : base(sm) { }

    public override void OnEnter()
    {
        base.OnEnter();

        hasLeftGround = false;
        isEndHit = false;

        animator.SetBool(IsMove, false);
        animator.SetBool(IsJump, false);
        animator.SetBool(IsHit, true);

        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxHit);
    }

    public override void OnUpdate()
    {
        base.OnUpdate();

        player.MoveHitOnly();

        if (!player.Grounded)
        {
            hasLeftGround = true;
            return;
        }

        if (hasLeftGround && player.Grounded && !isEndHit)
        {
            isEndHit = true;
            player.EndHit();
        }
    }

    public override void OnExit()
    {
        base.OnExit();
        animator.SetBool(IsHit, false);
    }
}
