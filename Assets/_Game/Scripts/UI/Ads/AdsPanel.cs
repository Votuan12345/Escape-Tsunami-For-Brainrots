using Cysharp.Threading.Tasks;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class AdsPanel : PanelUI
{
    [SerializeField] private Button bounsButton;
    [SerializeField] private Button bounsX2Button;
    [SerializeField] private List<PackAdsItem> packAdsItems = new();
    [SerializeField] private Transform arrowSelected;

    private int currentPackIndex = 0;
    private PackAdsItem CurrentItem =>
    currentPackIndex >= 0 && currentPackIndex < packAdsItems.Count
        ? packAdsItems[currentPackIndex]
        : null;

    protected override void Start()
    {
        base.Start();
        bounsButton.onClick.AddListener(OnClickBouns);
        bounsX2Button.onClick.AddListener(OnClickBounsX2);

        if (packAdsItems == null || packAdsItems.Count == 0)
        {
            GameLogger.LogError("AdsPanel: packAdsItems is empty");
            return;
        }

        CurrentItem.Show(true);
        arrowSelected.position = CurrentItem.ArrowPos;
    }

    private void OnClickBouns()
    {
        //ManagerAds.ins.ShowInterstitial();
        UIManager.Instance.PlaySFXButton();

        if (CurrentItem == null) return;

        GameManager.Instance.UpdateMoney(CurrentItem.RewardCount);

        UIManager.Instance.AdsLoop().Forget();
        Show(false);
        NextCurrentIndex();
    }

    private void OnClickBounsX2()
    {
        UIManager.Instance.PlaySFXButton();

        if (CurrentItem == null) return;

        // ManagerAds.ins.ShowRewarded((x) =>
        // {
        //     GameManager.Instance.UpdateMoney(CurrentItem.RewardCount * 2);
        //
        //     UIManager.Instance.AdsLoop().Forget();
        //     Show(false);
        //     NextCurrentIndex();
        // });

    }
    private void OnEnable()
    {
        // ManagerAds.ins.ShowMrec();
        // ManagerAds.ins.HideBanner();
    }

    private void OnDisable()
    {
        // ManagerAds.ins.ShowBanner();
        // ManagerAds.ins.HideMrec();
    }

    public override void Show(bool isShow)
    {
        GameManager.Instance.CameraSwitcher.SwitchCamera(isShow ? Game.Camera.CameraType.Shop : Game.Camera.CameraType.Follow);

        gameObject.SetActive(isShow);

        Time.timeScale = isShow ? 0f : 1f;
    }

    private void NextCurrentIndex()
    {
        CurrentItem.Show(false);
        
        currentPackIndex++;
        if(currentPackIndex >= packAdsItems.Count)
        {
            currentPackIndex = 0;
        }

        CurrentItem.Show(true);
        arrowSelected.position = packAdsItems[currentPackIndex].ArrowPos;
    }
}
