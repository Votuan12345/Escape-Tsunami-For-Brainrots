using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryPanel : PanelUI
{
    [Header("Database")]
    [SerializeField] private InventoryDatabaseSO inventoryDatabase;

    [Header("Category Panels")]
    [SerializeField] private InventoryTap startTap;
    [SerializeField] private List<InventoryCategoryPanel> categoryPanels;

    [Header("Scroll rect")]
    [SerializeField] private ScrollRect scrollRect;

    private InventoryCategoryPanel currentPanel;
    private InventoryTap currentTap;

    // Equipped runtime cache
    private readonly Dictionary<string, EquippedInventory> equippedInventories = new();

    public InventoryTap CurrentTap => currentTap;

    #region Unity Life Cycle

    #endregion

    #region Init

    public void Init()
    {
        equippedInventories.Clear();

        // Cache equipped inventories
        var equippedList = DataManager.Instance.PlayerData.EquippedInventories;
        foreach (var item in equippedList)
        {
            if (!equippedInventories.ContainsKey(item.inventoryId))
                equippedInventories.Add(item.inventoryId, item);
        }

        // Bind events & hide all panels
        foreach (var panel in categoryPanels)
        {
            panel.OnUnlockRequest += HandleUnlockRequest;
            panel.OnEquipRequest += HandleEquipRequest;
            panel.gameObject.SetActive(false);
        }

        // Show default tab
        if (startTap != null)
            ShowCategory(startTap);
    }

    #endregion

    #region Tabs

    public void ShowCategory(InventoryTap tap)
    {
        if (tap == null || currentTap == tap)
            return;

        // Fade old tap
        currentTap?.ShowOutline(false);

        // Set new tap
        currentTap = tap;
        currentTap.ShowOutline(true);

        // Hide old panel
        currentPanel?.gameObject.SetActive(false);

        // Show new panel
        currentPanel = GetPanel(tap.Type);
        if (currentPanel == null)
            return;

        currentPanel.gameObject.SetActive(true);

        currentPanel.Show(
            inventoryDatabase.GetByType(tap.Type),
            DataManager.Instance.InventoryMap,
            equippedInventories
        );

        scrollRect.content = currentPanel.transform as RectTransform;
    }

    private InventoryCategoryPanel GetPanel(InventoryType type)
    {
        for (int i = 0; i < categoryPanels.Count; i++)
        {
            if (categoryPanels[i].Type == type)
                return categoryPanels[i];
        }
        return null;
    }

    #endregion

    #region Events From Items

    private void HandleUnlockRequest(string inventoryId, InventoryItemUI item)
    {
        if (string.IsNullOrEmpty(inventoryId) || item == null)
            return;

        // ManagerAds.ins.ShowRewarded((x) =>
        // {
        //     GameManager.Instance.UpdateInventoryAdsProgress(inventoryId);
        //
        //     if (!DataManager.Instance.InventoryMap.TryGetValue(inventoryId, out var data))
        //         return;
        //
        //     var config = inventoryDatabase.GetById(inventoryId);
        //     if (config == null)
        //         return;
        //
        //     item.UpdateAdsText();
        //
        //     if (data.IsUnlocked(config))
        //     {
        //         item.Unlock();
        //     }
        //});
    }

    private void HandleEquipRequest(string inventoryId, bool equip)
    {
        if (string.IsNullOrEmpty(inventoryId))
            return;

        GameManager.Instance.UpdateEquipInventory(inventoryId, equip);
    }

    #endregion

    #region PanelUI

    public override void Show(bool isShow)
    {
        base.Show(isShow);

        GameManager.Instance.CameraSwitcher.SwitchCamera(
            isShow ? Game.Camera.CameraType.Shop
                   : Game.Camera.CameraType.Follow
        );
    }

    #endregion
}
