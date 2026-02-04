using UnityEngine;

public class WeaponController : MonoBehaviour
{
    [SerializeField] private MeshFilter meshFilter;
    [SerializeField] private MeshRenderer meshRenderer;

    public void Apply(WeaponVisualData data)
    {
        if (data == null)
        {
            gameObject.SetActive(false);
            return;
        }

        meshFilter.sharedMesh = data.Mesh;
        meshRenderer.sharedMaterials = data.Materials;

        transform.localPosition = data.LocalPosition;
        transform.localRotation = Quaternion.Euler(data.LocalRotation);
        transform.localScale = data.Scale;

        gameObject.SetActive(true);
    }

    public void Clear()
    {
        meshFilter.sharedMesh = null;
        gameObject.SetActive(false);
    }
}
