using System;
using System.Collections.Generic;
using UnityEngine;

public class InventoryCategoryPanel : MonoBehaviour
{
    [SerializeField] private InventoryType type;
    [SerializeField] private InventoryItemUI itemPrefab;

    private readonly List<InventoryItemUI> slots = new();
    private InventoryItemUI currentItem;

    public InventoryType Type => type;

    public event Action<string, bool> OnEquipRequest;
    public event Action<string, InventoryItemUI> OnUnlockRequest;

    public void Show(
        IReadOnlyList<InventoryDataSO> list,
        Dictionary<string, InventoryData> runtimeData,
        HashSet<string> equipped
    )
    {
        EnsureSlotCount(list.Count);

        for (int i = 0; i < slots.Count; i++)
        {
            if (i >= list.Count)
            {
                slots[i].gameObject.SetActive(false);
                continue;
            }

            var so = list[i];
            var slot = slots[i];

            runtimeData.TryGetValue(so.Id, out var data);
            bool isEquipped = equipped.Contains(so.Id);

            slot.gameObject.SetActive(true);
            slot.Setup(so, data, isEquipped, this);

            if (isEquipped)
                currentItem = slot;
        }
    }

    private void EnsureSlotCount(int count)
    {
        while (slots.Count < count)
        {
            var slot = Instantiate(itemPrefab, transform);
            slots.Add(slot);
        }
    }

    public void OnItemClicked(InventoryItemUI item, bool unlocked)
    {
        if (unlocked)
        {
            // case: unequip
            if (currentItem == item && currentItem != null)
            {
                currentItem.SetOutline(false);
                currentItem = null;
                OnEquipRequest?.Invoke(item.Id, false);
                return;
            }
            
            // case: equip new item
            if (currentItem != null)
            {
                currentItem.SetOutline(false);
                OnEquipRequest?.Invoke(currentItem.Id, false);
            }
            
            currentItem = item;
            currentItem.SetOutline(true);
            OnEquipRequest?.Invoke(item.Id, true);
        }
        else
        {
            OnUnlockRequest?.Invoke(item.Id, item);
        }
    }
}
