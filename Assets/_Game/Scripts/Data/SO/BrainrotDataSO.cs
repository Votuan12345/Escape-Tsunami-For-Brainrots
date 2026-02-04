using UnityEngine;
using Sirenix.OdinInspector;

[CreateAssetMenu(
    fileName = "BrainrotData",
    menuName = "Brainrot/Data",
    order = 0
)]

public class BrainrotDataSO : ScriptableObject
{
    [Title("Identity")]
    [SerializeField]
    private string id;

    [SerializeField]
    private string displayName;

    [SerializeField]
    private BrainrotRarity rarity;

    [SerializeField]
    private BrainrotVariant variant;

    [Title("Economy")]
    [SerializeField]
    private float basePrice;

    [SerializeField]
    private float moneyPerSecond;

    [SerializeField]
    private int cup;

    [Title("Stats")]
    [SerializeField, MinValue(1f)]
    private float weight;

    [SerializeField, MinValue(1f)]
    private float noiseRadius;

    [SerializeField, MinValue(1f)]
    private float lifeTimeSeconds;

    [Title("Prefab")]
    [SerializeField]
    private BrainrotController prefab;

    [SerializeField]
    private Sprite icon;

    // =========================
    // Public API (READ ONLY)
    // =========================
    public string Id => id;
    public string DisplayName => displayName;
    public BrainrotRarity Rarity => rarity;
    public BrainrotVariant Variant => variant;
    public float BasePrice => basePrice;
    public float MoneyPerSecond => moneyPerSecond;
    public float Weight => weight;
    public float LifeTimeSeconds => lifeTimeSeconds;
    public Sprite Icon => icon;
    public BrainrotController Prefab => prefab;
    public int Cup => cup;  
    public float NoiseRadius => noiseRadius;

#if UNITY_EDITOR
    public void SetEconomy(float price, float moneyPerSecond, int cup)
    {
        this.basePrice = price;
        this.moneyPerSecond = moneyPerSecond;
        this.cup = cup;
    }

    public void SetStats(float weight, float noiseRadius)
    {
        this.weight = weight;
        this.noiseRadius = noiseRadius;
    }

    public void SetRarity(BrainrotRarity rarity)
    {
        this.rarity = rarity;
    }
#endif
}

public enum BrainrotRarity
{
    Common,
    Rare,
    Epic,
    Legend,
    Mythic,
    BrainrotGod,
    Secret
}

public enum BrainrotVariant
{
    Normal,
    Green,   
    Gold,
    Diamond,
    Blood,    
    Rainbow 
}

