using System;

public class BrainrotEvents
{
    public event Action OnSecured;
    public Action<HouseController> OnReturnToHouse;
    public Action OnExpired;
    public Action<BrainrotController> OnInvalidated;
    public Action<BrainrotController> OnRemovedFromSpawn;
    public Action<BrainrotController> OnSell;
    public Action<BrainrotController> OnPick;

    public void RaiseSecured()
    {
        OnSecured?.Invoke();
        OnSecured = null;
    }

    public void Reset()
    {
        OnSecured = null;
        OnReturnToHouse = null;
        OnExpired = null;
        OnInvalidated = null;
        OnRemovedFromSpawn = null;
        OnSell = null;
        OnPick = null;
    }
}
