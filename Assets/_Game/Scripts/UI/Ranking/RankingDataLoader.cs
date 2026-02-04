using System.Collections.Generic;
using UnityEngine;

public static class RankingDataLoader
{
    private static List<RankingEntry> _cached;

    public static List<RankingEntry> LoadFromJson(string json)
    {
        if (_cached != null)
            return _cached;

        if (string.IsNullOrEmpty(json))
        {
            Debug.LogError("Ranking json is null or empty");
            _cached = new List<RankingEntry>();
            return _cached;
        }

        _cached = JsonUtilityWrapper.FromJson<RankingEntry>(json);
        return _cached;
    }

    public static void ClearCache()
    {
        _cached = null;
    }
}
