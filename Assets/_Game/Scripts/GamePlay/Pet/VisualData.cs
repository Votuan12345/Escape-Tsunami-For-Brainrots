using UnityEngine;

[System.Serializable]
public class PetVisualData
{
    public Mesh mesh;
    public Material[] materials;
}

[System.Serializable]
public class WeaponVisualData
{
    public Mesh Mesh;
    public Material[] Materials;

    [Header("Transform")]
    public Vector3 LocalPosition;
    public Vector3 LocalRotation;
    public Vector3 Scale = Vector3.one;
    
    [Header("Can Attack")]
    public bool canAttack = true;
}

