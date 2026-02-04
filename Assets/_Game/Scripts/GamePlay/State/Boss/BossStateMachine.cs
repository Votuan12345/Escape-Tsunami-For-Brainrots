using UnityEngine;

public class BossStateMachine : StateMachine
{
    public readonly BossSleepState SleepState;
    public readonly BossPatrolState PatrolState;
    public readonly BossChaseState ChaseState;
    public readonly BossAttackState AttackState;

    public readonly BossController boss;
    public readonly Animator animator;

    public BossStateMachine(BossController boss, Animator animator)
    {
        this.boss = boss;
        this.animator = animator;

        SleepState = new BossSleepState(this);
        PatrolState = new BossPatrolState(this);
        ChaseState = new BossChaseState(this);
        AttackState = new BossAttackState(this);
    }

    public void OnNoiseHeard(Vector3 pos)
    {
        if (CurrentState == SleepState)
            ChangeState(PatrolState);
    }

}
