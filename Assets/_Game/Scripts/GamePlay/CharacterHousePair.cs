using Game.Player;
using Sirenix.OdinInspector;
using System;
using UnityEngine;

[Serializable]
public class CharacterHousePair
{
    [Header("Refs")]
    public MonoBehaviour character;
    public HouseController house;

    [Header("Runtime")]
    [ReadOnly] public string id;

    public bool IsPlayer => character is PlayerController;
}
