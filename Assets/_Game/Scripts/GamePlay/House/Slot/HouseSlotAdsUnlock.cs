using UnityEngine;
using System.Collections;
using Cysharp.Threading.Tasks;
using System;
using System.Threading;

public class HouseSlotAdsUnlock : MonoBehaviour
{
    [SerializeField] private HouseSlot slot;
    [SerializeField] private float standTimeRequired = 1.5f;
    [SerializeField] private GameObject lockIcon;
    [SerializeField] private CircleFillController fillView;

    private CancellationTokenSource cts;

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
        if (!slot.IsAdsSlot || slot.IsUnlocked)
            return;

        if (!IsOwner(other))
            return;

        StopTask();
        cts = new CancellationTokenSource();
        UnlockFlow().Forget();
    }

    private void OnTriggerExit(Collider other)
    {
        if (!IsOwner(other))
            return;

        StopTask();
    }

    public void ShowLockIcon(bool isShow)
    {
        lockIcon.SetActive(isShow);
    }

    private async UniTask UnlockFlow()
    {
        float elapsed = 0f;
        fillView.SetFill(0f);

        try
        {
            while (elapsed < standTimeRequired)
            {
                await UniTask.Yield(PlayerLoopTiming.Update, cts.Token);

                elapsed += Time.deltaTime;
                float t = elapsed / standTimeRequired;

                fillView.SetFill(t);
            }

            fillView.SetFill(1f);

            // ManagerAds.ins.ShowRewarded((x) =>
            // {
            //     ShowLockIcon(false);
            //     slot.Unlock();
            // });
        }

        catch (OperationCanceledException)
        {
            fillView.SetFill(0f);
        }
    }


    private bool IsOwner(Collider other)
    {
        return true;
    }
}
