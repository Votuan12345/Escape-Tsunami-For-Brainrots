using System;

[Serializable]
public class HouseSlotConfig
{
    public string slotId;
    public HouseSlotState defaultState;

    public HouseSlotConfig() { }
    public HouseSlotConfig(string slotId, HouseSlotState defaultState)
    {
        this.slotId = slotId;
        this.defaultState = defaultState;
    }
}
