using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine;

#if UNITY_EDITOR
using UnityEditor;
#endif

public class OutfitPanel : PanelUI
{
    [Header("Database")]
    [SerializeField] private OutfitDatabaseSO outfitDatabase;

    [Header("Items")]
    [SerializeField] private List<OutfitItem> items = new();
    [SerializeField] private RectTransform itemParent;

    private readonly Dictionary<string, OutfitItem> itemMap = new();
    private OutfitItem currentItem;

    public OutfitItem CurrentItem => currentItem;

    #region ================= INIT =================

    public void Init()
    {
        itemMap.Clear();
        currentItem = null;

        var outfitDatas = DataManager.Instance.OutfitMap;
        string equippedOutfitId = DataManager.Instance.PlayerData.EquippedOutfitId;

        foreach (var item in items)
        {
            if (item == null || item.OutfitSO == null)
                continue;

            var so = item.OutfitSO;

            if (!outfitDatas.TryGetValue(so.Id, out var runtimeData))
                continue;

            bool isEquipped = so.Id == equippedOutfitId;

            item.Init(runtimeData, isEquipped);
            item.OnClicked += OnItemClicked;

            itemMap[so.Id] = item;

            if (isEquipped)
                currentItem = item;
        }

        if (currentItem == null)
        {
            foreach (var item in items)
            {
                if (item.IsUnlocked)
                {
                    ForceEquip(item);
                    break;
                }
            }
        }
    }

    #endregion

    #region ================= CLICK LOGIC =================

    private void OnItemClicked(OutfitItem item)
    {
        if (item == null)
            return;

        if (item.IsUnlocked)
        {
            if (currentItem == item)
                return;

            SwitchEquip(item);
        }
        else
        {
            HandleUnlockRequest(item.OutfitSO.Id, item);
        }

        UIManager.Instance.PlaySFXButton();
    }

    #endregion

    #region ================= UNLOCK =================

    private void HandleUnlockRequest(string outfitId, OutfitItem item)
    {
        // Ads progress
        // ManagerAds.ins.ShowRewarded((x) =>
        // {
        //     GameManager.Instance.UpdateOutfitAdsProgress(outfitId);
        //
        //     var data = DataManager.Instance.OutfitMap[outfitId];
        //     var config = outfitDatabase.GetById(outfitId);
        //
        //     item.UpdateAdsText();
        //
        //     if (data.IsUnlocked(config))
        //     {
        //         GameManager.Instance.UpdateCup(config.BonusCup);
        //         item.Unlock();
        //         SwitchEquip(item);
        //     }
        // });
    }

    #endregion

    #region ================= EQUIP =================

    private void SwitchEquip(OutfitItem newItem)
    {
        if (currentItem != null)
            currentItem.SetOutline(false);

        currentItem = newItem;
        currentItem.SetOutline(true);

        GameManager.Instance.UpdateEquipOutfit(
            newItem.OutfitSO.Id
        );
    }

    private void ForceEquip(OutfitItem item)
    {
        currentItem = item;
        currentItem.SetOutline(true);

        GameManager.Instance.UpdateEquipOutfit(
            item.OutfitSO.Id
        );
    }

    #endregion

    public override void Show(bool isShow)
    {
        base.Show(isShow);

        GameManager.Instance.CameraSwitcher.SwitchCamera(
            isShow
                ? Game.Camera.CameraType.Shop
                : Game.Camera.CameraType.Follow
        );
    }

#if UNITY_EDITOR
    #region ================= EDITOR =================

    [Button("Find All OutfitItem Children")]
    private void Editor_FindAllItems()
    {
        items.Clear();
        var found = GetComponentsInChildren<OutfitItem>(true);
        items.AddRange(found);

        EditorUtility.SetDirty(this);
        Debug.Log($"[OutfitPanel] Found {items.Count} OutfitItem(s)");
    }

    [Button("Spawn All Outfit Items")]
    private void Editor_SpawnAllItems(OutfitItem prefab)
    {
        if (outfitDatabase == null || prefab == null)
        {
            GameLogger.LogError("OutfitDatabase or Prefab is null");
            return;
        }

        ClearAllItemChildren();

        foreach (var so in outfitDatabase.GetAll())
        {
            var item = Instantiate(prefab, itemParent);
            item.EditorSetupFromSO(so);
            items.Add(item);
        }

        EditorUtility.SetDirty(this);
        GameLogger.Log("Spawn Outfit Items DONE");
    }

    [Button("Clear All Item Children")]
    private void ClearAllItemChildren()
    {
        var found = GetComponentsInChildren<OutfitItem>(true);

        foreach (var item in found)
        {
            if (Application.isPlaying)
                Destroy(item.gameObject);
            else
                DestroyImmediate(item.gameObject);
        }

        items.Clear();
        itemMap.Clear();
        currentItem = null;

        EditorUtility.SetDirty(this);
    }

    #endregion
#endif
}
