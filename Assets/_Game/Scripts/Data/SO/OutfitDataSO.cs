using UnityEngine;

[CreateAssetMenu(
    menuName = "DataConfig/Outfit/Outfit Data",
    fileName = "OutfitDataSO_")]
public class OutfitDataSO : ScriptableObject
{
    [Header("Identity")]
    [SerializeField] private string id;

    [Header("Visual")]
    [SerializeField] private Sprite icon;
    [SerializeField] private Sprite background;

    [Header("Unlock")]
    [Tooltip("Number of ad views required to unlock. If it's 0, it's free.")]
    [SerializeField] private int adsToUnlock;

    [Header("Reward")]
    [Tooltip("Cup bonus when this outfit is unlocked")]
    [SerializeField] private int bonusCup;

    public string Id => id;

    public Sprite Icon => icon;
    public Sprite Background => background;

    public int AdsToUnlock => adsToUnlock;
    public bool IsFree => adsToUnlock <= 0;

    public int BonusCup => bonusCup;
}
