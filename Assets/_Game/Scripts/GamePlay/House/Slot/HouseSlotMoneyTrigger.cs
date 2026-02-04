using Game.Player;
using UnityEngine;

public class HouseSlotMoneyTrigger : MonoBehaviour
{
    [SerializeField] private HouseSlot slot;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out IHouseOwnerActor actor))
            return;

        if (!slot.House.IsOwner(actor))
            return;

        TryCollect(actor);
    }

    private void TryCollect(IHouseOwnerActor actor)
    {
        if (!slot.IsOccupied)
            return;

        var brainrot = slot.CurrentBrainrot;
        if (brainrot == null)
            return;

        var money = brainrot.Money;
        if (money.CurrentMoney <= 0)
            return;

        float amount = money.CurrentMoney;
        money.Reset();

        slot.CollectMoney();
        actor.CollectMoney(amount);
    }
}
