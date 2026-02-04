using UnityEngine;
using Cysharp.Threading.Tasks;
using System;
using System.Threading;

public class BrainrotAdsUnlock : MonoBehaviour
{
    [Header("Config")]
    [SerializeField] private float standTimeRequired = 1.5f;

    [Header("View")]
    [SerializeField] private GameObject lockIcon;
    [SerializeField] private CircleFillController fillView;

    private CancellationTokenSource cts;
    private BrainrotController brainrotLock;

    public void Init(BrainrotController brainrot)
    {
        brainrotLock = brainrot;
        ShowLock(true);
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
        UnlockFlow().Forget();
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag(GameConst.PlayerTag))
            return;

        StopTask();
        fillView.SetFill(0f);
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
                fillView.SetFill(elapsed / standTimeRequired);
            }

            fillView.SetFill(1f);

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

    public void SetVisible(bool visible)
    {
        if (lockIcon != null)
            lockIcon.SetActive(visible);
    }

    public void SetPosYLockIcon(float posY)
    {
        lockIcon.transform.position = new Vector3(lockIcon.transform.position.x, posY, transform.position.z);
    }
}
