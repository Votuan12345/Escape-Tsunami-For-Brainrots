using UnityEngine;

public class BossChaseState : BossBaseState
{
    private float repathTimer;
    private const float RepathInterval = 0.2f; // delay set pos

    public BossChaseState(BossStateMachine sm) : base(sm) { }

    public override void OnEnter()
    {
        boss.Agent.isStopped = false;
        animator.SetBool(Move, true);

        boss.VFXWarning.Play();
    }

    public override void OnUpdate()
    {
        if (boss.AttackTrigger.HasTargets && boss.CanAttack)
        {
            sm.ChangeState(sm.AttackState);
            return;
        }

        if (boss.CurrentTarget == null)
        {
            sm.ChangeState(sm.PatrolState);
            return;
        }

        repathTimer -= Time.deltaTime;
        if (repathTimer <= 0f)
        {
            repathTimer = RepathInterval;
            boss.Agent.SetDestination(boss.CurrentTarget.position);
        }
    }


    public override void OnExit()
    {
        animator.SetBool(Move, false);
        boss.VFXWarning.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }
}
