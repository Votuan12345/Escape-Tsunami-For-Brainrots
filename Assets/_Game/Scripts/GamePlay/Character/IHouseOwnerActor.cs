using UnityEngine;

public interface IHouseOwnerActor : IHouseOwner
{
    bool IsPlayerHome { get; }
    void OnBrainrotPlacedInHouse();
    void CollectMoney(float amount);
    BrainrotController CurrentBrainrot { get; }
}
