using Cysharp.Text;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class UpgradePanel : PanelUI
{
    [Header("Strength Panel")]
    [SerializeField] private StrengthConfigs strengthConfigs;
    [SerializeField] private TextMeshProUGUI currentStrengthTxt;
    [SerializeField] private TextMeshProUGUI nextStrengthTxt;
    [SerializeField] private TextMeshProUGUI priceNextStrengthTxt;
    [SerializeField] private Button buyStrength;
    [SerializeField] private Button adsStrength;
    [SerializeField] private GameObject fadeImage;
    
    [Header("Speed Panel")] 
    [SerializeField] private SpeedConfigs speedConfigs;
    [SerializeField] private TextMeshProUGUI currentSpeedTxt;
    [SerializeField] private TextMeshProUGUI nextSpeedTxt;
    [SerializeField] private TextMeshProUGUI priceNextSpeedTxt;
    [SerializeField] private Button buySpeed;
    [SerializeField] private Button adsSpeed;
    [SerializeField] private GameObject fadeImageSpeed;
    
    private int _strengthPrice;
    private int _speedPrice;
    private PlayerData _playerData;

    protected override void Start()
    {
        base.Start();
        buyStrength.onClick.AddListener(OnClickBuyStrength);
        adsStrength.onClick.AddListener(OnClickAdsStrength);
        
        buySpeed.onClick.AddListener(OnClickBuySpeed);
        adsSpeed.onClick.AddListener(OnClickAdsSpeed);
    }

    public void Init()
    {
        _playerData = DataManager.Instance.PlayerData;

        // ===== Strength =====
        _strengthPrice = strengthConfigs.GetPriceByLevel(_playerData.StrengthLevel);
        SetStrengthLevelTxt(_playerData.StrengthLevel);
        SetPriceNextStrength(_strengthPrice);

        // ===== Speed =====
        _speedPrice = speedConfigs.GetPriceByLevel(_playerData.SpeedLevel);
        SetSpeedLevelTxt(_playerData.SpeedLevel);
        SetPriceNextSpeed(_speedPrice);

        UpdateButtonState();
    }

    private void UpdateButtonState()
    {
        // ===== Strength =====
        bool canBuyStrength = _playerData.Money >= _strengthPrice && _strengthPrice > 0;
        buyStrength.interactable = canBuyStrength;
        fadeImage.SetActive(!canBuyStrength);

        // ===== Speed =====
        bool canBuySpeed = _playerData.Money >= _speedPrice && _speedPrice > 0;
        buySpeed.interactable = canBuySpeed;
        fadeImageSpeed.SetActive(!canBuySpeed);
    }
    #region Strength
    private void OnClickAdsStrength()
    {
        // ManagerAds.ins.ShowRewarded((x) =>
        // {
        //     BuyStrength();
        // });
    }

    private void OnClickBuyStrength()
    {
        if(_playerData.Money >= _strengthPrice)
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxBuy);
            GameManager.Instance.UpdateMoney(-_strengthPrice);
            BuyStrength();
            UpdateButtonState();
        }
    }

    private void BuyStrength()
    {
        GameManager.Instance.UpdateStrengthLevel();

        _strengthPrice = speedConfigs.GetPriceByLevel(_playerData.StrengthLevel);
        SetStrengthLevelTxt(_playerData.StrengthLevel);
        SetPriceNextStrength(_strengthPrice);
    }

    private void SetStrengthLevelTxt(int currentLevel)
    {
        currentStrengthTxt.SetText(ZString.Concat(currentLevel));
        nextStrengthTxt.SetText(ZString.Concat(currentLevel + 1));
    }

    private void SetPriceNextStrength(int price)
    {
        using(var sb = MoneyFormatter.Format(price, "$"))
        {
            priceNextStrengthTxt.SetText(sb);
        }
    }
    #endregion

    #region Speed
    private void OnClickAdsSpeed()
    {
        // ManagerAds.ins.ShowRewarded(success =>
        // {
        //     if (!success) return;
        //     BuySpeed();
        //     UpdateButtonState();
        // });
    }

    private void OnClickBuySpeed()
    {
        if (_playerData.Money < _speedPrice)
            return;

        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxBuy);
        GameManager.Instance.UpdateMoney(-_speedPrice);

        BuySpeed();
        UpdateButtonState();
    }
    
    private void BuySpeed()
    {
        GameManager.Instance.UpdateSpeedLevel();

        _speedPrice = speedConfigs.GetPriceByLevel(_playerData.SpeedLevel);
        SetSpeedLevelTxt(_playerData.SpeedLevel);
        SetPriceNextSpeed(_speedPrice);
    }
    
    private void SetSpeedLevelTxt(int currentLevel)
    {
        currentSpeedTxt.SetText(ZString.Concat(currentLevel));
        nextSpeedTxt.SetText(ZString.Concat(currentLevel + 1));
    }

    private void SetPriceNextSpeed(int price)
    {
        using (var sb = MoneyFormatter.Format(price, "$"))
        {
            priceNextSpeedTxt.SetText(sb);
        }
    }
#endregion
    
    public override void Show(bool isShow)
    {
        if (isShow)
        {
            UpdateButtonState();
        }

        base.Show(isShow);
    }
}
