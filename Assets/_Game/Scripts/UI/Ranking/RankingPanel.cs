using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class RankingPanel : PanelUI
{
    [Header("UI")]
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private Transform contentRoot;
    [SerializeField] private RankingItemUI itemPrefab;
    [SerializeField] private Sprite playerBg;
    [SerializeField] private Sprite npcBg;
    
    [Header("Settings")]
    [SerializeField] private int visibleCount = 30;
    [SerializeField] private float scrollDuration = 0.45f;

    private readonly List<RankingItemUI> _items = new();

    public override void Show(bool isShow)
    {
        base.Show(isShow);

        if (isShow)
        {
            GameManager.Instance.CameraSwitcher.SwitchCamera(Game.Camera.CameraType.Shop);
            RefreshUI();
        }
        else
        {
            GameManager.Instance.CameraSwitcher.SwitchCamera(Game.Camera.CameraType.Follow);
        }
    }

    private void RefreshUI()
    {
        var ranking = GameManager.Instance.RankingManager.Ranking;
        int playerRank = GameManager.Instance.RankingManager.PlayerRank;

        GetDisplayRange(playerRank, ranking.Count, out int startIndex, out int count);

        EnsureItemCount(count);

        for (int i = 0; i < count; i++)
        {
            int dataIndex = startIndex + i;
            var entry = ranking[dataIndex];

            Sprite bg = entry.isPlayer ? playerBg : npcBg;

            _items[i].Bind(dataIndex + 1, entry, bg);
            _items[i].gameObject.SetActive(true);
        }

        HideUnused(count);
        ScrollToPlayer(playerRank - 1 - startIndex, count);
    }

    #region Scroll & Range
    private void GetDisplayRange(
        int playerRank,
        int total,
        out int start,
        out int count)
    {
        count = Mathf.Min(visibleCount, total);

        start = playerRank - count / 2 - 1;
        start = Mathf.Clamp(start, 0, Mathf.Max(0, total - count));
    }

    private void ScrollToPlayer(int playerIndex, int count)
    {
        if (count <= 1)
            return;

        float normalized = 1f - (float)playerIndex / Mathf.Max(1, count - 1);

        scrollRect.DOVerticalNormalizedPos(
            Mathf.Clamp01(normalized),
            scrollDuration
        ).SetEase(Ease.OutCubic);
    }

    #endregion

    #region Item Pool
    private void EnsureItemCount(int count)
    {
        while (_items.Count < count)
        {
            var item = Instantiate(itemPrefab, contentRoot);
            _items.Add(item);
        }
    }

    private void HideUnused(int used)
    {
        for (int i = used; i < _items.Count; i++)
            _items[i].gameObject.SetActive(false);
    }

    #endregion
}
