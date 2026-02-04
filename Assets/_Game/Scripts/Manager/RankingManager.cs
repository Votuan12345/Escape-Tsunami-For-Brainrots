using System.Collections.Generic;
using UnityEngine;

public class RankingManager : MonoBehaviour
{
    [SerializeField] private TextAsset rankingJson;

    public IReadOnlyList<RankingEntry> Ranking => _ranking;
    public int PlayerRank => _playerRank;

    private List<RankingEntry> _ranking;
    private int _playerRank;

    public event System.Action OnRankingUpdated;

    private void Start()
    {
        BuildRanking();
        UIManager.Instance.InGameUI.UpdateRankUI(_playerRank);

        GameManager.Instance.OnCupChanged += HandleCupChanged;
    }

    private void OnDestroy()
    {
        if (GameManager.Instance != null)
            GameManager.Instance.OnCupChanged -= HandleCupChanged;
    }

    private void HandleCupChanged(int newCup)
    {
        BuildRanking();
        UIManager.Instance.InGameUI.UpdateRankUI(_playerRank);
    }

    private void BuildRanking()
    {
        _ranking = RankingService.BuildRanking(
            out _playerRank,
            rankingJson.text
        );

        OnRankingUpdated?.Invoke();
    }
}
