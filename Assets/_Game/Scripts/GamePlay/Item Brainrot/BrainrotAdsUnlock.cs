using UnityEngine;

public class BrainrotAdsUnlock : AdsTrigger
{
    private BrainrotController _brainrotLock;

    public void Init(BrainrotController brainrot)
    {
        _brainrotLock = brainrot;
        ShowLock(true);
    }

    protected override void HandleUnlock()
    {
        ShowLock(false);
        _brainrotLock?.Unlock();
        gameObject.SetActive(false);
    }

    public void SetVisible(bool visible)
    {
        lockIcon?.SetActive(visible);
    }

    public void SetPosYLockIcon(float posY)
    {
        lockIcon.transform.position = new Vector3(lockIcon.transform.position.x, posY, transform.position.z);
    }
}
