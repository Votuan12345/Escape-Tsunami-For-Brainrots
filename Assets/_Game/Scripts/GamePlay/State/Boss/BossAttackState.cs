using Cysharp.Threading.Tasks;
using System.Collections.Generic;
using UnityEngine;

public class BossAttackState : BossBaseState
{
    private bool hasHit;
    private HashSet<Transform> targets;

    public BossAttackState(BossStateMachine sm) : base(sm) 
    {
        targets = new HashSet<Transform>();
    }

    public override void OnEnter()
    {
        if (!boss.CanAttack)
        {
            sm.ChangeState(sm.ChaseState);
            return;
        }

        targets.Clear();
        foreach(var t in boss.AttackTrigger.Targets)
        {
            if (t == null || targets.Contains(t)) continue;
            targets.Add(t);
        }

        boss.Agent.isStopped = true;
        boss.CanAttack = false;

        hasHit = false;
        animator.SetBool(Attack, true);

        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxBossAttack);
    }

    public override void OnExit()
    {
        animator.SetBool(Attack, false);
        targets?.Clear();
        base.OnExit();
    }

    public void OnAttackHit()
    {
        if (hasHit) return;
        hasHit = true;

        foreach (var target in targets)
        {
            if (target == null)
                continue;

            if (target.TryGetComponent(out IHitReceiver receiver))
            {
                receiver.ApplyHit(new HitInfo(receiver.MyHouse.position, boss.HorizontalForce,
                    boss.VerticalForce, null));
            }
        }
    }


    /// ANIMATION EVENT
    public void OnAttackFinished()
    {
        boss.StartAttackCooldown().Forget();

        if (boss.CurrentTarget != null)
            sm.ChangeState(sm.ChaseState);
        else
            sm.ChangeState(sm.PatrolState);
    }
}
