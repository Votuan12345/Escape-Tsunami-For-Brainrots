using Cysharp.Text;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StrengthPanel : PanelUI
{
    [SerializeField] private StrengthConfigs configs;
    [SerializeField] private TextMeshProUGUI currentStrengthTxt;
    [SerializeField] private TextMeshProUGUI nextStrengthTxt;
    [SerializeField] private TextMeshProUGUI priceNextStrengthTxt;
    [SerializeField] private Button buyStrength;
    [SerializeField] private Button adsStrength;
    [SerializeField] private GameObject fadeImage;

    private int currentPrice;
    private PlayerData playerData;

    protected override void Start()
    {
        base.Start();
        buyStrength.onClick.AddListener(OnClickBuyStrength);
        adsStrength.onClick.AddListener(OnClickAdsStrength);
    }

    public void Init()
    {
        playerData = DataManager.Instance.PlayerData;
        currentPrice = configs.GetPriceByLevel(playerData.StrengthLevel);
        SetStrengthLevelTxt(playerData.StrengthLevel);
        SetPriceNextStrength(currentPrice);

        UpdateButtonState();
    }

    private void UpdateButtonState()
    {
        bool check = playerData.Money >= currentPrice && currentPrice > 0;

        buyStrength.interactable = check;
        fadeImage.SetActive(!check);
    }

    private void OnClickAdsStrength()
    {
        // ManagerAds.ins.ShowRewarded((x) =>
        // {
        //     BuyStrength();
        // });
    }

    private void OnClickBuyStrength()
    {
        if(playerData.Money >= currentPrice)
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxBuy);
            GameManager.Instance.UpdateMoney(-currentPrice);
            BuyStrength();
            UpdateButtonState();
        }
    }

    private void BuyStrength()
    {
        GameManager.Instance.UpdateStrengthLevel();

        currentPrice = configs.GetPriceByLevel(playerData.StrengthLevel);
        SetStrengthLevelTxt(playerData.StrengthLevel);
        SetPriceNextStrength(currentPrice);
    }

    public void SetStrengthLevelTxt(int currentLevel)
    {
        currentStrengthTxt.SetText(ZString.Concat("Level", currentLevel));
        nextStrengthTxt.SetText(ZString.Concat("Level", currentLevel + 1));
    }

    public void SetPriceNextStrength(int price)
    {
        using(var sb = MoneyFormatter.Format(price, "$"))
        {
            priceNextStrengthTxt.SetText(sb);
        }
    }

    public override void Show(bool isShow)
    {
        if (isShow)
        {
            UpdateButtonState();
        }

        base.Show(isShow);
    }
}
