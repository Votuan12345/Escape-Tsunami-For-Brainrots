using UnityEngine;

public abstract class NpcChaseBaseState : NpcBaseState
{
    protected float repathInterval = 0.3f;
    protected float repathTimer;

    protected NpcChaseBaseState(NpcStateMachine sm) : base(sm)
    {
    }

    protected abstract Transform GetTargetTransform();
    protected abstract bool CanChase();
    protected abstract bool CanAttack();

    public override void OnEnter()
    {
        animator.SetBool(IsMove, true);
        repathTimer = 0f;
    }

    public override void OnUpdate()
    {
        if (!CanChase())
        {
            sm.ChangeState(sm.IdleState);
            return;
        }

        if (CanAttack())
        {
            sm.ChangeState(sm.AttackState);
            return;
        }

        if (npc.Movement.Agent.isOnOffMeshLink)
        {
            npc.Movement.UpdateLinkData();
            sm.ChangeState(sm.OffMeshTraversalState);
            return;
        }

        repathTimer -= Time.deltaTime;
        if (repathTimer <= 0f)
        {
            npc.MoveTo(GetTargetTransform().position);
            repathTimer = repathInterval;
        }
    }

    public override void OnExit()
    {
        animator.SetBool(IsMove, false);
        npc.StopMove();
    }
}