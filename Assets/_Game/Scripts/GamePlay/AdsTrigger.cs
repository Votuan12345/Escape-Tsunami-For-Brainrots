using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Threading;
using Cysharp.Threading.Tasks;
using System;

public abstract class AdsTrigger : MonoBehaviour
{
    [Header("Config")] [SerializeField] protected float standTimeRequired = 1.5f;

    [Header("View")] [SerializeField] protected GameObject lockIcon;
    [SerializeField] protected CircleFillController fillView;

    protected CancellationTokenSource cts;

    protected virtual void OnDestroy()
    {
        StopTask();
    }

    protected virtual void StopTask()
    {
        cts?.Cancel();
        cts?.Dispose();
        cts = null;
    }

    protected virtual void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(GameConst.PlayerTag))
            return;
    
        StopTask();
        cts = new CancellationTokenSource();
        
        ShowLock(true);
        UnlockFlow().Forget();
    }

    protected virtual void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag(GameConst.PlayerTag))
            return;

        StopTask();
        fillView.SetFill(0f);
    }

    protected virtual async UniTask UnlockFlow()
    {
        var elapsed = 0f;
        fillView.SetFill(0f);

        try
        {
            while (elapsed < standTimeRequired)
            {
                await UniTask.Yield(PlayerLoopTiming.Update, cts.Token);

                elapsed += Time.deltaTime;
                fillView.SetFill(elapsed / standTimeRequired);
            }

            fillView.SetFill(1f);

            if (ManagerAds.ins == null)
            {
                HandleUnlock();
                return;
            }
            if (ManagerAds.ins.enableAds)
            {
                ManagerAds.ins.ShowRewarded(success =>
                {
                    if (!success) return;
                
                    HandleUnlock();
                });
            }
            else
            {
                HandleUnlock();
            }
        }
        catch (OperationCanceledException)
        {
            fillView.SetFill(0f);
        }
    }

    protected abstract void HandleUnlock();
    
    protected virtual void ShowLock(bool isShow)
    {
        if (lockIcon != null)
            lockIcon.SetActive(isShow);
    }
}