using UnityEngine;

public class BrainrotOwnership
{
    public Transform CurrentHolder;
    public Transform Home;

    public bool IsPlayerHome;

    public void Reset()
    {
        CurrentHolder = null;
        Home = null;
        IsPlayerHome = false;
    }
}
