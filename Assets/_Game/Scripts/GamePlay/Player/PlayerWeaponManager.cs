using Game.Player;
using System.Collections.Generic;
using UnityEngine;

public class PlayerWeaponManager : MonoBehaviour
{
    [Header("Weapon")]
    [SerializeField] private WeaponController weaponController;
    [SerializeField] private List<PlayerWeaponBinding> bindings;

    private Dictionary<string, PlayerWeaponBinding> bindingMap;
    private PlayerController player;
    private string currentWeaponId;

    private void Awake()
    {
        BuildMap();
        weaponController.Clear();
    }

    public void Init(PlayerController player, PlayerData playerData)
    {
        this.player = player;

        var weaponId = playerData.GetEquippedInventoryId(InventoryType.Weapon);
        var config = GameManager.Instance.GetInventoryDataSOById(weaponId);
        
        if (!string.IsNullOrEmpty(weaponId) && config != null)
        {
            EquipWeapon(weaponId);
            player.BuffStats.AddMoney(config.Buff.coinPercent);
            player.BuffStats.AddMoveSpeed(config.Buff.speedPercent);

            UIManager.Instance.InGameUI.EnableAttackButton(config.WeaponVisual.canAttack);
        }
    }

    #region Build

    private void BuildMap()
    {
        bindingMap = new Dictionary<string, PlayerWeaponBinding>();

        foreach (var b in bindings)
        {
            if (b == null || string.IsNullOrEmpty(b.inventoryId))
                continue;

            if (b.attackConfig == null)
            {
                GameLogger.LogWarning($"Weapon attack config missing: {b.inventoryId}");
                continue;
            }

            bindingMap[b.inventoryId] = b;
        }
    }

    #endregion

    #region Equip

    public void EquipWeapon(string inventoryId)
    {
        if (currentWeaponId == inventoryId)
            return;

        ClearWeapon();

        if (string.IsNullOrEmpty(inventoryId))
            return;

        var inventorySO =
            GameManager.Instance.GetInventoryDataSOById(inventoryId);

        if (inventorySO == null || inventorySO.WeaponVisual == null)
        {
            GameLogger.LogWarning($"Weapon visual missing: {inventoryId}");
            return;
        }

        // 1️⃣ APPLY VISUAL (shared)
        weaponController.Apply(inventorySO.WeaponVisual);

        // 2️⃣ APPLY PLAYER ATTACK
        if (bindingMap.TryGetValue(inventoryId, out var binding))
        {
            if (!inventorySO.WeaponVisual.canAttack)
            {
                player.AttackController.SetPlayerWeapon(null);
            }
            else player.AttackController.SetPlayerWeapon(binding.attackConfig);
        }
        else
        {
            GameLogger.LogWarning($"Weapon binding not found: {inventoryId}");
        }

        currentWeaponId = inventoryId;
    }

    public void UnEquipWeapon(string inventoryId)
    {
        if (currentWeaponId != inventoryId)
            return;

        ClearWeapon();
    }

    private void ClearWeapon()
    {
        currentWeaponId = null;
        weaponController.Clear();
        player.AttackController.ClearWeapon();
    }

    #endregion
}
