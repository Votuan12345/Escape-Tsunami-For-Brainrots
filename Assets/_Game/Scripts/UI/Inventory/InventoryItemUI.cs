using Cysharp.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

[System.Serializable]
public struct BuffUI
{
    public TextMeshProUGUI buffTxt;
    public GameObject parent;
}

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
    [SerializeField] private BuffUI buffCoin;
    [SerializeField] private BuffUI buffSpeed;
    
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
        if (buffCoin.parent != null || buffCoin.buffTxt != null)
        {
            if (so.Buff.HasCoinBuff)
            {
                buffCoin.parent.SetActive(true);
                buffCoin.buffTxt.SetText(ZString.Concat("+", Mathf.FloorToInt(so.Buff.coinPercent), "%"));
            }
            else
            {
                buffCoin.parent.SetActive(false);
            }
        }

        if (buffSpeed.parent != null || buffSpeed.buffTxt != null)
        {
            if (so.Buff.HasSpeedBuff)
            {
                buffSpeed.parent.SetActive(true);
                buffSpeed.buffTxt.SetText(ZString.Concat("+", Mathf.FloorToInt(so.Buff.speedPercent), "%"));
            }
            else
            {
                buffSpeed.parent.SetActive(false);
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
