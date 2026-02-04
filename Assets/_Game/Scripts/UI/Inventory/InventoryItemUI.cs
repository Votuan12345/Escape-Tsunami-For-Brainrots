using Cysharp.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class InventoryItemUI : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Image bgImage;
    [SerializeField] private Image iconImage;
    [SerializeField] private Button button;
    [SerializeField] private GameObject outline;
    [SerializeField] private Color lockColor = Color.black;

    [Header("Ads")]
    [SerializeField] private GameObject adsParent;
    [SerializeField] private TextMeshProUGUI adsTxt;

    [Header("Buff")]
    [SerializeField] private TextMeshProUGUI buffCoinTxt;
    [SerializeField] private TextMeshProUGUI buffSpeedTxt;

    private InventoryDataSO dataSO;
    private InventoryData runtimeData;
    private InventoryCategoryPanel owner;
    private bool isUnlocked;

    public string Id => dataSO.Id;

    public void Setup(
        InventoryDataSO so,
        InventoryData data,
        bool equipped,
        InventoryCategoryPanel owner
    )
    {
        this.dataSO = so;
        this.runtimeData = data;
        this.owner = owner;

        isUnlocked = data.IsUnlocked(so);

        bgImage.sprite = so.Background;
        iconImage.sprite = so.Icon;

        if (adsParent != null)
            adsParent.SetActive(!isUnlocked && !so.IsFree);

        iconImage.color = (isUnlocked || so.IsFree) ? Color.white : lockColor;

        UpdateAdsText();

        // ===== BUFF UI =====
        if (buffCoinTxt != null)
        {
            if (so.Buff.HasCoinBuff)
            {
                buffCoinTxt.gameObject.SetActive(true);
                buffCoinTxt.SetText(ZString.Concat("+", Mathf.FloorToInt(so.Buff.coinPercent), "%"));
            }
            else
            {
                buffCoinTxt.gameObject.SetActive(false);
            }
        }

        if (buffSpeedTxt != null)
        {
            if (so.Buff.HasSpeedBuff)
            {
                buffSpeedTxt.gameObject.SetActive(true);
                buffSpeedTxt.SetText(ZString.Concat("+", Mathf.FloorToInt(so.Buff.speedPercent), "%"));
            }
            else
            {
                buffSpeedTxt.gameObject.SetActive(false);
            }
        }
        // ===================
        SetOutline(equipped);

        button.onClick.RemoveAllListeners();
        button.onClick.AddListener(OnClick);
    }

    public void Unlock()
    {
        isUnlocked = true;
        adsParent?.SetActive(false);

        iconImage.color = Color.white;

        owner.OnItemClicked(this, isUnlocked);
    }

    public void UpdateAdsText()
    {
        if (adsTxt != null)
        {
            adsTxt.SetText(
                $"{runtimeData.CurrentAdsWatched}/{dataSO.AdsToUnlock}"
            );
        }
    }

    private void OnClick()
    {
        owner.OnItemClicked(this, isUnlocked);
    }

    public void SetOutline(bool value)
    {
        outline?.SetActive(value);
    }
}
