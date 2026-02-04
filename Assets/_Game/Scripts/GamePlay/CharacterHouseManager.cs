using System.Collections.Generic;
using UnityEngine;

public class CharacterHouseManager : MonoBehaviour
{
    [Header("Data")]
    [SerializeField] private TextAsset npcNameJson;

    [Header("Pairs")]
    [SerializeField] private List<CharacterHousePair> pairs = new();

    private UniqueNamePool namePool;

    private void Awake()
    {
        namePool = new UniqueNamePool(npcNameJson);
        InitAll();
    }

    private void InitAll()
    {
        foreach (var pair in pairs)
        {
            InitPair(pair);
        }
    }

    private void InitPair(CharacterHousePair pair)
    {
        pair.id = GenerateId();
        pair.house.IsPlayerHome = pair.IsPlayer;

        if (pair.character is ICharacterId idChar)
            idChar.SetId(pair.id);

        if (pair.house is ICharacterId idHouse)
            idHouse.SetId(pair.id);

        if (pair.IsPlayer)
        {
            return;
        }

        var name = namePool.Get();

        if (pair.character is INameAssignable nameChar)
            nameChar.SetName(name);

        if (pair.house is INameAssignable nameHouse)
            nameHouse.SetName(name);
    }

    private string GenerateId()
    {
        return System.Guid.NewGuid().ToString("N");
    }
}
