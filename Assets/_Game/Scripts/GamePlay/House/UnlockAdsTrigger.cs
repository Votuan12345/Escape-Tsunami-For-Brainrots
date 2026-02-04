using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Threading;
using Cysharp.Threading.Tasks;
using System;

public class UnlockAdsTrigger : MonoBehaviour
{
    [SerializeField] private float standTimeRequired = 1.5f;

    [Header("View")]
    [SerializeField] private GameObject lockIcon;
    [SerializeField] private CircleFillController fillView;
    private HouseSlotManager _slotManager;
    
    private CancellationTokenSource cts;

    public void Init(HouseSlotManager slotManager, bool isEnable)
    {
        _slotManager = slotManager;
        gameObject.SetActive(isEnable);
        ShowLock(isEnable);
    }
    
    private void OnDestroy()
    {
        StopTask();
    }

    private void StopTask()
    {
        cts?.Cancel();
        cts?.Dispose();
        cts = null;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(GameConst.PlayerTag))
            return;

        StopTask();
        cts = new CancellationTokenSource();
        UnlockSlotFlow().Forget();
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag(GameConst.PlayerTag))
            return;

        StopTask();
        fillView.SetFill(0f);
    }

    private async UniTask UnlockSlotFlow()
    {
        float elapsed = 0f;
        fillView.SetFill(0f);
        ShowLock(true);
        
        try
        {
            while (elapsed < standTimeRequired)
            {
                await UniTask.Yield(PlayerLoopTiming.Update, cts.Token);

                elapsed += Time.deltaTime;
                fillView.SetFill(elapsed / standTimeRequired);
            }

            fillView.SetFill(1f);
            ShowLock(false);
            _slotManager.UnlockSlots();
            
            // ManagerAds.ins.ShowRewarded(success =>
            // {
            //     if (!success) return;
            //
            //     ShowLock(false);
            //     brainrotLock?.Unlock();
            //     gameObject.SetActive(false);
            // });
        }
        catch (OperationCanceledException)
        {
            fillView.SetFill(0f);
        }
    }

    private void ShowLock(bool isShow)
    {
        if (lockIcon != null)
            lockIcon.SetActive(isShow);
    }
}
