using Game.Player;
using System.Collections.Generic;
using UnityEngine;

public class PetManager : MonoBehaviour
{
    [Header("Pet Parent")]
    [SerializeField] private Transform petParent;

    [Header("Pet Prefab")]
    [SerializeField] private PetController petPrefab;

    [Header("Follow Target")]
    [SerializeField] private Transform followTarget;

    private PetController currentPet;
    private string currentPetId;

    public void Init(PlayerController player, PlayerData playerData)
    {
        var petId = playerData.GetEquippedInventoryId(InventoryType.Pet);

        var config = GameManager.Instance.GetInventoryDataSOById(petId);

        if (!string.IsNullOrEmpty(petId) && config != null)
        {
            EquipPet(petId);
            player.BuffStats.AddMoney(config.Buff.coinPercent);
            player.BuffStats.AddMoveSpeed(config.Buff.speedPercent);
        }
    }

    public void EquipPet(string inventoryId)
    {
        if (string.IsNullOrEmpty(inventoryId))
        {
            DisableCurrentPet();
            return;
        }

        if (currentPetId == inventoryId)
            return;

        DisableCurrentPet();

        var config = GameManager.Instance.GetInventoryDataSOById(inventoryId);
        if (config == null || config.Type != InventoryType.Pet)
            return;

        var pet = GetOrCreatePet();
        pet.ApplyVisual(config.PetVisual);

        pet.gameObject.SetActive(true);
        currentPet = pet;
        currentPetId = inventoryId;
    }

    public void DisableCurrentPet()
    {
        if (currentPet == null)
            return;

        currentPet.gameObject.SetActive(false);
        currentPetId = null;
    }

    private PetController GetOrCreatePet()
    {
        if (currentPet != null)
            return currentPet;

        var pet = Instantiate(petPrefab, petParent);
        pet.Init(followTarget);
        pet.gameObject.SetActive(false);
        return pet;
    }
}
