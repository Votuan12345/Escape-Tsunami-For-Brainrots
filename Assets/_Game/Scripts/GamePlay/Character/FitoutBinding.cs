using System;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class FitoutBinding
{
    [Header("Identity")]
    public string fitoutId;

    [Header("GameObjects")]
    public List<GameObject> enableObjects = new();
    public List<GameObject> disableObjects = new();

    [Header("Material Overrides")]
    public List<RendererMaterialOverride> materialOverrides = new();

    public void Apply()
    {
        // Enable objects
        if (enableObjects != null)
        {
            foreach (var go in enableObjects)
            {
                if (go != null)
                    go.SetActive(true);
            }
        }

        // Disable objects
        if (disableObjects != null)
        {
            foreach (var go in disableObjects)
            {
                if (go != null)
                    go.SetActive(false);
            }
        }

        // Apply material overrides
        foreach (var m in materialOverrides)
            m?.Apply();
    }

    public void Reset()
    {
        if (enableObjects != null)
        {
            foreach (var go in enableObjects)
            {
                if (go != null)
                    go.SetActive(false);
            }
        }
    }
}

[Serializable]
public class RendererMaterialOverride
{
    [SerializeField] private Renderer target;

    [Tooltip("Index trong renderer.materials")]
    [SerializeField] private int materialIndex = 0;

    [SerializeField] private Material overrideMaterial;

    // cache để restore
    [NonSerialized] private Material cachedOriginal;

    public void Apply()
    {
        if (target == null || overrideMaterial == null)
            return;

        var mats = target.materials;

        if (materialIndex < 0 || materialIndex >= mats.Length)
        {
            GameLogger.LogWarning(
                $"[Fitout] Invalid material index {materialIndex} on {target.name}"
            );
            return;
        }

        // cache original
        cachedOriginal ??= mats[materialIndex];

        mats[materialIndex] = overrideMaterial;
        target.materials = mats;
    }

    public void Restore()
    {
        if (target == null || cachedOriginal == null)
            return;

        var mats = target.materials;

        if (materialIndex < 0 || materialIndex >= mats.Length)
            return;

        mats[materialIndex] = cachedOriginal;
        target.materials = mats;

        cachedOriginal = null;
    }
}


