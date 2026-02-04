using UnityEngine;

[CreateAssetMenu(
    menuName = "DataConfig/Inventory/Inventory Data",
    fileName = "InventoryDataSO_")]
public class InventoryDataSO : ScriptableObject
{
    [Header("Identity")]
    [SerializeField] private string id;
    [SerializeField] private InventoryType type;

    [Header("Visual")]
    [SerializeField] private Sprite icon;
    [SerializeField] private Sprite background;

    [Header("Unlock")]
    [Tooltip("Number of ad views required to unlock. If it's 0, it's free.")]
    [SerializeField] private int adsToUnlock;

    [Header("Buff")]
    [SerializeField] private InventoryBuff buff;

    [Header("Pet Visual")]
    [SerializeField] private PetVisualData petVisual;

    [Header("Weapon Visual")]
    [SerializeField] private WeaponVisualData weaponVisual;

    // =======================
    // Public getters
    // =======================

    public string Id => id;
    public InventoryType Type => type;

    public Sprite Icon => icon;
    public Sprite Background => background;

    public int AdsToUnlock => adsToUnlock;
    public bool IsFree => adsToUnlock <= 0;

    public InventoryBuff Buff => buff;
    public PetVisualData PetVisual => petVisual;
    public WeaponVisualData WeaponVisual => weaponVisual;
}

public enum InventoryType
{
    Weapon,
    Vehicle,
    Pet
}

[System.Serializable]
public struct InventoryBuff
{
    [Range(0f, 20f)]
    public float coinPercent;   // +% coin

    [Range(0f, 20f)]
    public float speedPercent;  // +% speed

    public bool HasCoinBuff => coinPercent > 0f;
    public bool HasSpeedBuff => speedPercent > 0f;
}

