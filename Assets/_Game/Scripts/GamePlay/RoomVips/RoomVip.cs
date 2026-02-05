
using UnityEngine;

public class RoomVip : AdsTrigger
{
    [SerializeField] private string roomVipID;
    
    private bool isUnlock = false;
    
    public string RoomVipID => roomVipID;
    
    public void Init(bool isUnlocked)
    {
        this.isUnlock = isUnlocked;
        ShowLock(!isUnlock);
        gameObject.SetActive(!isUnlock);
    }

    public void SetRoomVipID(string roomVipID)
    {
        this.roomVipID = roomVipID;
    }
    
    protected override void OnTriggerEnter(Collider other)
    {
        if(isUnlock) return;
        base.OnTriggerEnter(other);
    }

    protected override void OnTriggerExit(Collider other)
    {
        if(isUnlock) return;
        base.OnTriggerExit(other);
    }
    
    protected override void HandleUnlock()
    {
        ShowLock(false);
        isUnlock = true;
        GameManager.Instance.UpdateRoomVipCollected(roomVipID);
        gameObject.SetActive(false);
    }
}