using System;
using System.Collections.Generic;

[Serializable]
public class OutfitRuntimeCollection
{
    public List<OutfitRuntimeData> items = new();

    public OutfitRuntimeCollection() { }

    public OutfitRuntimeCollection(List<OutfitRuntimeData> items)
    {
        this.items = items;
    }

    public OutfitRuntimeData Get(string id)
    {
        return items.Find(x => x.Id == id);
    }

    public OutfitRuntimeData GetOrCreate(string id)
    {
        var data = Get(id);
        if (data != null)
            return data;

        data = new OutfitRuntimeData(id);
        items.Add(data);
        return data;
    }
}
