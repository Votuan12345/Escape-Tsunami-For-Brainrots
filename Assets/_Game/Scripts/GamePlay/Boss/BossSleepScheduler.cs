using Cysharp.Threading.Tasks;
using System;
using System.Threading;
using UnityEngine;

public class BossSleepScheduler : MonoBehaviour
{
    [SerializeField] private BossController boss;
    [SerializeField] private float sleepInterval = 90f;

    private CancellationTokenSource cts;

    private void OnEnable()
    {
        cts = new CancellationTokenSource();
        SleepLoop(cts.Token).Forget();
    }

    private void OnDisable()
    {
        cts?.Cancel();
        cts?.Dispose();
        cts = null;
    }

    private async UniTaskVoid SleepLoop(CancellationToken token)
    {
        try
        {
            while (true)
            {
                await UniTask.Delay(
                    TimeSpan.FromSeconds(sleepInterval),
                    cancellationToken: token
                );

                await TryEnterSleep(token);
            }
        }
        catch (OperationCanceledException) { }
    }

    private async UniTask TryEnterSleep(CancellationToken token)
    {
        if (boss.FSM.CurrentState is BossSleepState)
            return;

        while (boss.FSM.CurrentState is BossAttackState)
        {
            await UniTask.Yield(PlayerLoopTiming.Update, token);
        }

        boss.FSM.ChangeState(boss.FSM.SleepState);
    }
}
