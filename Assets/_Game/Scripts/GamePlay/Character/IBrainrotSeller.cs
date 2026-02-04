public interface IBrainrotSeller
{
    void SetSellSlot(HouseSlot slot);
    void ClearSellSlot(HouseSlot slot);
    void TrySell();
}
