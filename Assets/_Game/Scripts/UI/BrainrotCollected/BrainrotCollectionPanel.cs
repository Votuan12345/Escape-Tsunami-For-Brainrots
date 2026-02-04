using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class BrainrotCollectionPanel : PanelUI
{
    [Header("Data")]
    [SerializeField] private BrainrotDatabaseSO database;

    [Header("UI")]
    [SerializeField] private ScrollRect scrollRect;
    [SerializeField] private Image previewImage;

    [Header("Prefab")]
    [SerializeField] private BrainrotItemUI itemUIPrefab;

    [Header("Config")]
    [SerializeField] private BrainrotVariant startVariant;
    [SerializeField] private List<VariantBgConfig> variantBgConfigs;
    [SerializeField] private BrainrotVariantTab startTap;

    private readonly List<BrainrotItemUI> _slots = new();
    private readonly HashSet<string> collecteds = new();

    private BrainrotVariant _currentVariant;
    private BrainrotItemUI _currentButton;
    private BrainrotVariantTab _currentVariantTab;

    private PlayerData PlayerData => DataManager.Instance.PlayerData;
    public HashSet<string> Collecteds => collecteds;
    private bool built;

    public void Init()
    {
        foreach (var id in PlayerData.BrainrotsCollected)
            collecteds.Add(id);

        GameManager.Instance.OnAddBrainrotCollected += OnBrainrotCollected;
        BuildOnce();
    }

    public override void Show(bool isShow)
    {
        base.Show(isShow);

        if (!isShow) return;

        if(previewImage != null) previewImage.enabled = false;
        _currentButton?.Cancel();
        _currentButton = null;

        ShowVariant(startVariant, startTap);
    }

    // ================= CORE =================

    public void ShowVariant(BrainrotVariant variant, BrainrotVariantTab tab)
    {
        if (_currentVariantTab != null)
        { 
            if (_currentVariantTab != tab) 
            { 
                _currentVariantTab.ShowOnTap(false); 
            } 
            else return; 
        }

        _currentVariantTab = tab; 
        _currentVariantTab.ShowOnTap(true);

        _currentVariant = variant;

        var list = database.GetByVariant(variant);
        EnsureSlotCount(list.Count);

        for (int i = 0; i < _slots.Count; i++)
        {
            if (i >= list.Count)
            {
                _slots[i].gameObject.SetActive(false);
                continue;
            }

            var data = list[i];
            bool unlocked = collecteds.Contains(data.Id);

            var slot = _slots[i];
            slot.gameObject.SetActive(true);
            slot.Setup(data);
            slot.Init(unlocked, GetBg(variant), this);
        }

        scrollRect.verticalNormalizedPosition = 1f;
    }

    private void EnsureSlotCount(int count)
    {
        while (_slots.Count < count)
        {
            var slot = Instantiate(itemUIPrefab, scrollRect.content);
            _slots.Add(slot);
        }
    }

    private void OnBrainrotCollected(string id)
    {
        collecteds.Add(id);
    }

    public void ShowPreview(BrainrotItemUI item)
    {
        if (_currentButton == item) return;

        _currentButton?.Cancel();
        _currentButton = item;

        if (previewImage != null)
        {
            previewImage.enabled = true;
            previewImage.sprite = item.Icon;
        }
    }

    public Sprite GetBg(BrainrotVariant variant)
    {
        return variantBgConfigs.Find(v => v.variant == variant)?.bg;
    }

    private void BuildOnce()
    {
        if (built) return;
        built = true;

        var list = database.GetByVariant(BrainrotVariant.Normal);
        EnsureSlotCount(list.Count);

        foreach (var slot in _slots)
            slot.gameObject.SetActive(false);
    }

    public BrainrotItemUI CurrentButton => _currentButton;
}
