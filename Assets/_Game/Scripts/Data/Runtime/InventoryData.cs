using Sirenix.OdinInspector;
using UnityEngine;

[System.Serializable]
public class InventoryData
{
    [SerializeField, ReadOnly] private string id;
    [SerializeField] private int currentAdsWatched;

    public string Id => id;
    public int CurrentAdsWatched => currentAdsWatched;

    public InventoryData(string id)
    {
        this.id = id;
        currentAdsWatched = 0;
    }

    public InventoryData(string id, int currentAdsWatched)
    {
        this.id = id;
        this.currentAdsWatched = currentAdsWatched;
    }

    public bool IsUnlocked(InventoryDataSO config)
    {
        if (config == null)
            return false;

        if (config.IsFree)
            return true;

        return currentAdsWatched >= config.AdsToUnlock;
    }

    public void AddAdsProgress(int value, InventoryDataSO config)
    {
        currentAdsWatched = currentAdsWatched + value;

        if(config != null)
        {
            currentAdsWatched = Mathf.Clamp(currentAdsWatched, 0, config.AdsToUnlock);
        }
    }
}
