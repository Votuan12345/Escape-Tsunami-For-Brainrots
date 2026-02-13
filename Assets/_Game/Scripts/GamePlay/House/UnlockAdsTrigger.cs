using UnityEngine;

public class UnlockAdsTrigger : AdsTrigger
{
    private HouseSlotManager _slotManager;

    public void Init(HouseSlotManager slotManager)
    {
        _slotManager = slotManager;
    }
    
    protected override void HandleUnlock()
    {
        ShowLock(false);
        _slotManager.UnlockNextFloor();
    }
}
