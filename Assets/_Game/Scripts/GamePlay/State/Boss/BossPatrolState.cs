using UnityEngine;

public class BossPatrolState : BossBaseState
{
    private int index;

    public BossPatrolState(BossStateMachine sm) : base(sm) 
    { 

    }

    public override void OnEnter()
    {
        if (boss.PatrolPoints.Length == 0) return;

        boss.Agent.isStopped = false;
        animator.SetBool(Move, true);

        index = Random.Range(0, boss.PatrolPoints.Length);
        MoveNext();
    }

    public override void OnUpdate()
    {
        if (boss.AttackTrigger.HasTargets && boss.CanAttack)
        {
            sm.ChangeState(sm.AttackState);
            return;
        }

        if (boss.CurrentTarget != null)
        {
            sm.ChangeState(sm.ChaseState);
            return;
        }

        if (!boss.Agent.pathPending &&
            boss.Agent.remainingDistance <= boss.Agent.stoppingDistance)
        {
            MoveNext();
        }
    }


    private void MoveNext()
    {
        boss.Agent.SetDestination(boss.PatrolPoints[index].position);
        index = (index + 1) % boss.PatrolPoints.Length;
    }

    public override void OnExit()
    {
        animator.SetBool(Move, false);
    }
}
