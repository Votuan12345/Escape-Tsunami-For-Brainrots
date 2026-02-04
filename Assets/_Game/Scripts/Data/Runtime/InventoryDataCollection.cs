using System;
using System.Collections.Generic;

[Serializable]
public class InventoryDataCollection
{
    public List<InventoryData> items = new();

    public InventoryDataCollection() { }

    public InventoryDataCollection(List<InventoryData> items) { this.items = items; }
}
