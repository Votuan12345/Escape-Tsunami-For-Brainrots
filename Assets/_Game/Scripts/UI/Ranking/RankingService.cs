using System.Collections.Generic;

public static class RankingService
{
    public static List<RankingEntry> BuildRanking(out int playerRank, string json)
    {
        var list = new List<RankingEntry>();

        // Fake data
        foreach (var e in RankingDataLoader.LoadFromJson(json))
        {
            list.Add(new RankingEntry
            {
                name = e.name,
                flagId = e.flagId,
                cup = e.cup,
                isPlayer = false
            });
        }

        // Add player
        var player = new RankingEntry
        {
            name = "You",
            cup = DataManager.Instance.PlayerData.Cup,
            isPlayer = true
        };

        list.Add(player);

        // Sort DESC by cup
        list.Sort((a, b) => b.cup.CompareTo(a.cup));

        playerRank = list.FindIndex(x => x.isPlayer) + 1;

        return list;
    }
}
