using Cysharp.Threading.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System;
using UnityEngine.Serialization;

public class UIManager : Singleton<UIManager>
{
    [SerializeField] private InGameUI inGameUI;
    [FormerlySerializedAs("strengthPanel")] [SerializeField] private UpgradePanel upgradePanel;
    [SerializeField] private BrainrotCollectionPanel brainrotCollectionPanel;
    [SerializeField] private RewardUI rewardUI;
    [SerializeField] private RankingPanel rankingPanel;
    [SerializeField] private SettingUI settingsUI;
    [SerializeField] private InventoryPanel inventoryPanel;
    [SerializeField] private OutfitPanel outfitPanel;
    [SerializeField] private AdsPanel adsPanel;

    public AdsPanel AdsPanel => adsPanel;
    public OutfitPanel OutfitPanel => outfitPanel;
    public InventoryPanel InventoryPanel => inventoryPanel;
    public SettingUI SettingUI => settingsUI;
    public RankingPanel RankingPanel => rankingPanel;
    public RewardUI RewardUI => rewardUI;
    public BrainrotCollectionPanel BrainrotCollectionPanel => brainrotCollectionPanel;
    public UpgradePanel UpgradePanel => upgradePanel;
    public InGameUI InGameUI => inGameUI;

    private bool isAdsPaused;

    private void Start()
    {
        AdsLoop().Forget();

        upgradePanel.Init();
        brainrotCollectionPanel.Init();
        settingsUI.Init();
        inventoryPanel.Init();
        outfitPanel.Init();
    }

    public void PlaySFXButton()
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxButton);
    }

    public void PauseAdsTimer() => isAdsPaused = true;
    public void ResumeAdsTimer() => isAdsPaused = false;

    public async UniTask AdsLoop()
    {
        var token = this.GetCancellationTokenOnDestroy();
        float elapsed = 0f;

        if (ManagerAds.ins == null) return;
        if(!ManagerAds.ins.enableAds) return;
        
        try
        {
            while (elapsed < ManagerAds.ins.timeShowAds)
            {
                if (!isAdsPaused)
                {
                    elapsed += Time.deltaTime;
                }
            
                await UniTask.Yield(PlayerLoopTiming.Update, token);
            }

            Debug.Log("Pop ads show");
            adsPanel.Show(true);
        }
        catch (OperationCanceledException) { }
    }


}
