using System.Collections.Generic;
using UnityEngine;

public class UniqueNamePool
{
    private readonly List<string> names;
    private readonly HashSet<string> used = new();

    public UniqueNamePool(TextAsset jsonFile)
    {
        var data = JsonUtility.FromJson<NamePoolData>(jsonFile.text);
        names = new List<string>(data.names);
        Shuffle(names);
    }

    public string Get()
    {
        foreach (var n in names)
        {
            if (used.Add(n))
                return n;
        }

        var fallback = $"Npc_{used.Count + 1}";
        used.Add(fallback);
        return fallback;
    }

    private void Shuffle(List<string> list)
    {
        for (int i = list.Count - 1; i > 0; i--)
        {
            int j = Random.Range(0, i + 1);
            (list[i], list[j]) = (list[j], list[i]);
        }
    }
}
