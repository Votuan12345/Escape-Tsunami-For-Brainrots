using System;
using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class BrainrotSpawnGroup
{
    public string name;

    [Range(0, 100)]
    public float spawnChancePercent;

    [Tooltip("List of spawn locations for this group")]
    public List<Transform> spawnPoints;

    [Tooltip("Rarity groups")]
    public BrainrotRarity rarityGroup;

    [Header("Variant (applied AFTER rarity picked)")]
    public List<VariantWeight> variantWeights;
}

[System.Serializable]
public class VariantWeight
{
    public BrainrotVariant variant;
    [Range(0, 100)]
    public int weight;
}


