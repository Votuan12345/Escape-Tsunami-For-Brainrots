using System.Collections.Generic;
using UnityEngine;

public class NpcWeaponManager : MonoBehaviour
{
    [Header("Weapon")]
    [SerializeField] private WeaponController weaponController;
    [SerializeField] private List<NpcWeaponBinding> bindings;

    private Dictionary<string, NpcWeaponBinding> bindingMap;
    private string currentWeaponId;
    private NpcController npcController;

    private void Awake()
    {
        BuildMap();
        weaponController.Clear();
    }

    public void Init(NpcController npc)
    {
        npcController = npc;
        EquipRandomWeapon();
    }

    #region Build

    private void BuildMap()
    {
        bindingMap = new Dictionary<string, NpcWeaponBinding>();

        foreach (var b in bindings)
        {
            if (b == null || string.IsNullOrEmpty(b.inventoryId))
                continue;

            if (b.attackSource == null)
            {
                GameLogger.LogWarning(
                    $"NpcWeaponBinding missing attackSource: {b.inventoryId}"
                );
                continue;
            }

            bindingMap[b.inventoryId] = b;
            b.attackSource.gameObject.SetActive(false);
        }
    }

    #endregion

    #region Equip

    private void EquipRandomWeapon()
    {
        if (bindingMap.Count == 0)
        {
            GameLogger.LogWarning($"{name} has no NPC weapons.");
            return;
        }

        var keys = new List<string>(bindingMap.Keys);
        EquipWeapon(keys[Random.Range(0, keys.Count)]);
    }

    public void EquipWeapon(string inventoryId)
    {
        ClearWeapon();

        var inventorySO =
            GameManager.Instance.GetInventoryDataSOById(inventoryId);

        if (inventorySO == null || inventorySO.WeaponVisual == null)
        {
            GameLogger.LogWarning($"Weapon visual missing for NPC: {inventoryId}");
            return;
        }

        // 1️⃣ APPLY VISUAL
        weaponController.Apply(inventorySO.WeaponVisual);

        // 2️⃣ APPLY NPC ATTACK SOURCE
        if (bindingMap.TryGetValue(inventoryId, out var binding))
        {
            binding.attackSource.gameObject.SetActive(true);

            npcController.AttackController.SetAttackSource(binding.attackSource);
            npcController.AttackTrigger = binding.attackSource.AttackTrigger;
        }
        else
        {
            GameLogger.LogWarning($"NpcWeaponBinding not found: {inventoryId}");
        }

        currentWeaponId = inventoryId;
    }

    #endregion

    #region Clear

    private void ClearWeapon()
    {
        currentWeaponId = null;

        weaponController.Clear();

        npcController.AttackController.SetAttackSource(null);
        npcController.AttackTrigger = null;

        foreach (var b in bindingMap.Values)
        {
            if (b.attackSource != null)
                b.attackSource.gameObject.SetActive(false);
        }
    }

    #endregion
}
