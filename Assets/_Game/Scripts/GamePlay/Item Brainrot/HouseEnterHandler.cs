using UnityEngine;

public class HouseEnterHandler : MonoBehaviour
{
    [SerializeField] private HouseSlotManager slotManager;

    private void OnTriggerEnter(Collider other)
    {
        if (!other.TryGetComponent(out IHouseOwnerActor actor))
            return;

        if (!other.TryGetComponent(out ICharacterActor characterActor))
            return;

        if (!slotManager.House.IsOwner(actor))
            return;

        characterActor.CurrentActorZone = ActorZone.HouseInterior;

        var brainrot = actor.CurrentBrainrot;
        if (brainrot == null)
            return;

        slotManager.OnBrainrotEnteredHouse(actor, brainrot);
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.TryGetComponent(out IHouseOwnerActor actor))
            return;

        if (!other.TryGetComponent(out ICharacterActor characterActor))
            return;

        characterActor.CurrentActorZone = ActorZone.None;

        slotManager.CancelPending(actor.CurrentBrainrot);
    }
}
