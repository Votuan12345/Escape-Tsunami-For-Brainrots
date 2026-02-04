using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;

public class BossSleepState : BossBaseState
{
    private CancellationTokenSource cts;

    public BossSleepState(BossStateMachine fsm) : base(fsm) { }

    public override void OnEnter()
    {
        boss.Agent.isStopped = true;
        boss.Agent.velocity = Vector3.zero;
        boss.Weapon.SetActive(false);

        animator.SetBool(Sleep, true);

        cts = new CancellationTokenSource();
        SleepTimer(cts.Token).Forget();

        boss.VFXSleep.Play();
    }

    public override void OnExit()
    {
        base.OnExit();
        cts?.Cancel();
        cts?.Dispose();
        cts = null;

        animator.SetBool(Sleep, false);
        boss.Weapon.SetActive(true);
        boss.VFXSleep.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
    }

    private async UniTaskVoid SleepTimer(CancellationToken token)
    {
        try
        {
            await UniTask.Delay(TimeSpan.FromSeconds(boss.SleepDuration), cancellationToken: token);
            
            boss.StartAttackCooldown().Forget();

            await UniTask.Yield(cancellationToken: token);

            sm.ChangeState(sm.PatrolState);
        }
        catch (OperationCanceledException) { }
    }

    public void WakeUp()
    {
        sm.ChangeState(sm.PatrolState);
    }
}
