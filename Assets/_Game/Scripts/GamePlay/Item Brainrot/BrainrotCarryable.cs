using UnityEngine;

public class BrainrotCarryable
{
    public BrainrotRarity Rarity { get; private set; }
    public bool IsCarried { get; private set; }
    public Transform Carrier { get; private set; }

    public BrainrotCarryable(BrainrotRarity rarity)
    {
        Reset(rarity);
    }

    public void Reset(BrainrotRarity rarity)
    {
        Rarity = rarity;
        IsCarried = false;
        Carrier = null;
    }

    public void Pick(Transform carrier)
    {
        IsCarried = true;
        Carrier = carrier;
    }

    public void Drop()
    {
        IsCarried = false;
        Carrier = null;
    }
}