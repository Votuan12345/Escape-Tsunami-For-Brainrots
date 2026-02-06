public static class BrainrotSellResolver
{
    public static bool TrySell(
        IHouseOwnerActor actor,
        HouseSlot slot
    )
    {
        if (actor == null || slot == null)
            return false;

        if (!slot.IsOccupied)
            return false;

        if (!slot.House.IsOwner(actor))
            return false;

        var brainrot = slot.CurrentBrainrot;
        if (brainrot == null)
            return false;

        // 1. Remove to slot
        slot.RemoveBrainrot(brainrot);
        brainrot.SlotBinder.Detach();

        // 2. Return to pool
        brainrot.Invalidate(BrainrotInvalidateReason.Sold, false);

//        GameLogger.Log($"Sold brainrot at slot {slot.Index}");
        return true;
    }
}
