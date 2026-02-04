using UnityEngine;

[System.Serializable]
public class PlayerWeaponAttackConfig
{
    [Header("Cone Attack")]
    public float range = 2.5f;
    public float angle = 120f;

    [Header("Hit Filter")]
    public LayerMask targetMask;

    [Header("Hit Offset")]
    public float originHeight = 1.0f;
}
