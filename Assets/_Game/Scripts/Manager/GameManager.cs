using Game.Camera;
using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GameManager : Singleton<GameManager>
{
    [SerializeField] private CameraSwitcher _cameraSwitcher;
    [SerializeField] private RankingManager rankingManager;
    [SerializeField] private VibrationManager vibrationManager;
    [SerializeField] private InventoryDatabaseSO inventoryDatabase;
    [SerializeField] private OutfitDatabaseSO outfitDatabaseSO;
    [SerializeField] private TutorialManager tutorialManager;

    public event Action<int> OnChangeStrengthLevel;
    public event Action<int> OnChangeSpeedLevel;
    public event Action<string> OnAddBrainrotCollected;
    public event Action<int> OnCupChanged;
    public event Action<InventoryDataSO, bool> OnEquipInventory;
    public event Action<string> OnEquipOutfit;
    public event Action<float, bool> OnBuffCoin;
    
    public TutorialManager TutorialManager => tutorialManager;
    public VibrationManager VibrationManager => vibrationManager;
    public RankingManager RankingManager => rankingManager;
    public CameraSwitcher CameraSwitcher => _cameraSwitcher;
    private PlayerData playerData;

    protected override void Awake()
    {
        base.Awake();
        GameLogger.EnableLogging = false;
    }

    private void Start()
    {
        playerData = DataManager.Instance.PlayerData;
        if (ManagerAds.ins != null)
        {
            if (ManagerAds.ins.enableAds)
            {
                ManagerAds.ins.ShowBanner();
            }
        }
    }

    public void UpdateStrengthLevel()
    {
        int newStrengthLevel = playerData.StrengthLevel + 1;

        playerData.SetStrengthLevel(newStrengthLevel);
        OnChangeStrengthLevel?.Invoke(newStrengthLevel);
    }
    
    public void UpdateSpeedLevel()
    {
        int newSpeedLevel = playerData.SpeedLevel + 1;

        playerData.SetSpeedLevel(newSpeedLevel);
        OnChangeSpeedLevel?.Invoke(newSpeedLevel);
    }

    public void UpdateMoney(int amount)
    {
        if (amount == 0) return;

        int newMoney = playerData.Money + amount;
        playerData.SetMoney(newMoney);

        UIManager.Instance.RewardUI.StartRewardEffect(amount);
    }

    public void UpdateBrainrotCollected(string brainrotId)
    {
        if (playerData.UpdateBrainrotsCollected(brainrotId))
        {
            OnAddBrainrotCollected?.Invoke(brainrotId);
        }
    }
    
    public void UpdateRoomVipCollected(string roomVipId)
    {
        playerData.UpdateRoomVipCollected(roomVipId);
    }
    
    public void UpdateCup(int amount)
    {
        if (amount == 0) return;

        playerData.Cup += amount;

        playerData.Cup = Mathf.Max(0, playerData.Cup);

        UIManager.Instance.RewardUI.StartCupEffect(amount);
        OnCupChanged?.Invoke(playerData.Cup);
    }

    public void UpdateInventoryAdsProgress(string inventoryId)
    {
        var data = DataManager.Instance.InventoryMap[inventoryId];
        var config = inventoryDatabase.GetById(inventoryId);

        data.AddAdsProgress(1, config);
    }

    public void UpdateEquipInventory(string inventoryId, bool isRequipment)
    {
        var config = inventoryDatabase.GetById(inventoryId);

        if (isRequipment)
        {
            playerData.EquipInventory(config.Type, inventoryId);
        }

        else
        {
            playerData.UnequipInventory(config.Type);
        }

        if (config.Type == InventoryType.Weapon)
        {
            UIManager.Instance.InGameUI.EnableAttackButton(isRequipment && config.WeaponVisual.canAttack);
        }

        OnEquipInventory?.Invoke(config, isRequipment);
    }

    public void UpdateOutfitAdsProgress(string outfitId)
    {
        var data = DataManager.Instance.OutfitMap[outfitId];
        var config = outfitDatabaseSO.GetById(outfitId);

        data.AddAdsProgress(1, config);
    }

    public void UpdateEquipOutfit(string outfitId)
    {
        var config = outfitDatabaseSO.GetById(outfitId);

        playerData.SetEquippedOutfitId(outfitId);

        OnEquipOutfit?.Invoke(outfitId);
    }

    public void AddBuffCoin(float coinPercent)
    {
        OnBuffCoin?.Invoke(coinPercent, true);
    }

    public void RemoveBuffCoin(float coinPercent)
    {
        OnBuffCoin?.Invoke(coinPercent, false);
    }

    public InventoryDataSO GetInventoryDataSOById(string inventoryId)
    {
        return inventoryDatabase.GetById(inventoryId);
    }
}