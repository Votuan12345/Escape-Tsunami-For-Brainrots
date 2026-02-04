using TMPro;
using UnityEngine;
using UnityEngine.UI;
using System;
using Cysharp.Text;

public class OutfitItem : MonoBehaviour
{
    [Header("UI")]
    [SerializeField] private Image bgImage;
    [SerializeField] private Image iconImage;
    [SerializeField] private Button button;

    [Header("Ads UI")]
    [SerializeField] private GameObject adsParent;
    [SerializeField] private TextMeshProUGUI adsTxt;
    [SerializeField] private Color lockColor = Color.black;
    
    [Header("Cup Buff")]
    [SerializeField] private TextMeshProUGUI cupBuffTxt;

    [Header("State")]
    [SerializeField] private GameObject outline;

    [Header("Data")]
    [SerializeField] private OutfitDataSO outfitSO;

    private OutfitRuntimeData runtimeData;
    private bool isUnlocked;

    public OutfitDataSO OutfitSO => outfitSO;
    public bool IsUnlocked => isUnlocked;

    public event Action<OutfitItem> OnClicked;

    #region ================= EDITOR =================

#if UNITY_EDITOR
    public void EditorSetupFromSO(OutfitDataSO so)
    {
        if (so == null)
        {
            GameLogger.LogWarning("OutfitItem: OutfitDataSO is null");
            return;
        }

        outfitSO = so;

        if (bgImage != null)
            bgImage.sprite = so.Background;

        if (iconImage != null)
            iconImage.sprite = so.Icon;

        // Ads
        if (adsParent != null)
            adsParent.SetActive(!so.IsFree);

        iconImage.color = so.IsFree ? Color.white : lockColor;

        if (adsTxt != null)
            adsTxt.SetText(ZString.Concat(0, "/", so.AdsToUnlock));

        // Cup buff
        if (cupBuffTxt != null)
        {
            if (so.BonusCup > 0)
                cupBuffTxt.SetText(ZString.Concat("+", so.BonusCup));
            else
                cupBuffTxt.SetText("0");
        }

#if UNITY_EDITOR
        UnityEditor.EditorUtility.SetDirty(this);
#endif
    }
#endif

    #endregion

    #region ================= RUNTIME INIT =================

    public void Init(
        OutfitRuntimeData data,
        bool isEquipped
    )
    {
        runtimeData = data;
        isUnlocked = data.IsUnlocked(outfitSO);

        UpdateAdsText();

        // Outline
        SetOutline(isEquipped);

        // Ads UI
        if (adsParent != null)
            adsParent.SetActive(!isUnlocked);

        iconImage.color = isUnlocked ? Color.white : lockColor;

        // Button
        if (button != null)
        {
            button.onClick.RemoveAllListeners();
            button.onClick.AddListener(OnButtonClicked);
        }
    }

    #endregion

    #region ================= ADS & UNLOCK =================

    public void UpdateAdsText()
    {
        if (adsTxt != null && runtimeData != null)
        {
            adsTxt.SetText(
                ZString.Concat(
                    runtimeData.CurrentAdsWatched,
                    "/",
                    outfitSO.AdsToUnlock
                )
            );
        }
    }

    public void Unlock()
    {
        isUnlocked = true;

        if (adsParent != null)
            adsParent.SetActive(false);

        iconImage.color = Color.white;
        OnButtonClicked();
    }

    #endregion

    #region ================= CLICK =================

    private void OnButtonClicked()
    {
        OnClicked?.Invoke(this);
    }

    #endregion

    #region ================= HELPERS =================

    public void SetOutline(bool value)
    {
        if (outline != null)
            outline.SetActive(value);
    }

    #endregion
}
