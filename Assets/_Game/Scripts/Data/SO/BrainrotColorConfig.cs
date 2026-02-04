using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(
    fileName = "BrainrotColorConfig",
    menuName = "Brainrot/Color Config"
)]
public class BrainrotColorConfig : ScriptableObject
{
    [Header("Name Color (by Variant)")]
    public List<VariantColor> nameColors = new();

    [Header("Type Color (by Rarity)")]
    public List<RarityColor> typeColors = new();

    private Dictionary<BrainrotVariant, Color> nameLookup;
    private Dictionary<BrainrotRarity, Color> typeLookup;

    private void OnEnable()
    {
        BuildLookup();
    }

    public void BuildLookup()
    {
        nameLookup = new Dictionary<BrainrotVariant, Color>();
        typeLookup = new Dictionary<BrainrotRarity, Color>();

        foreach (var c in nameColors)
            nameLookup[c.variant] = c.color;

        foreach (var c in typeColors)
            typeLookup[c.rarity] = c.color;
    }

    // =========================
    // Public API
    // =========================

    public Color GetNameColor(BrainrotVariant variant)
    {
        return nameLookup != null && nameLookup.TryGetValue(variant, out var c)
            ? c
            : Color.white;
    }

    public Color GetTypeColor(BrainrotRarity rarity)
    {
        return typeLookup != null && typeLookup.TryGetValue(rarity, out var c)
            ? c
            : Color.white;
    }
}

[Serializable]
public struct VariantColor
{
    public BrainrotVariant variant;
    public Color color;
}

[Serializable]
public struct RarityColor
{
    public BrainrotRarity rarity;
    public Color color;
}

