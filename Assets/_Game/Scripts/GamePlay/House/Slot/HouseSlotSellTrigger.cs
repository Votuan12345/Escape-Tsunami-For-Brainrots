using UnityEngine;

public class HouseSlotSellTrigger : MonoBehaviour
{
    [SerializeField] private HouseSlot slot;

    private IBrainrotSeller currentSeller;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out IHouseOwnerActor actor))
            return;

        if (!other.TryGetComponent(out IBrainrotSeller seller))
            return;

        if (!slot.House.IsOwner(actor))
            return;

        currentSeller = seller;
        seller.SetSellSlot(slot);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.TryGetComponent(out IBrainrotSeller seller))
            return;

        if (seller == currentSeller)
        {
            seller.ClearSellSlot(slot);
            currentSeller = null;
        }
    }
}
