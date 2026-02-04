using UnityEngine;

public class PetController : MonoBehaviour
{
    [Header("Id")]
    private string inventoryId;

    [Header("Follow Target")]
    [SerializeField] private Transform target;

    [Header("Follow Settings")]
    [SerializeField] private float followDistance = 2f;
    [SerializeField] private float heightOffset = 0f;
    [SerializeField] private float followSpeed = 8.5f;
    [SerializeField] private float rotateSpeed = 5f;

    [Header("Orbit Settings")]
    [SerializeField] private float orbitRadius = 1.2f;
    [SerializeField] private float orbitSpeed = 60f;

    [Header("Ref")]
    [SerializeField] private MeshFilter meshFilter;
    [SerializeField] private MeshRenderer meshRenderer;

    private float orbitAngle;
    public string InventoryId => inventoryId;

    public void Init(Transform followTarget)
    {
        target = followTarget;
        orbitAngle = Random.Range(0f, 360f);
    }

    public void ApplyVisual(PetVisualData visual)
    {
        meshFilter.sharedMesh = visual.mesh;
        meshRenderer.sharedMaterials = visual.materials;
    }

    private void LateUpdate()
    {
        if (target == null)
            return;

        UpdateOrbit();
        FollowTarget();
        RotateToTarget();
    }

    private void UpdateOrbit()
    {
        orbitAngle += orbitSpeed * Time.deltaTime;
        if (orbitAngle > 360f)
            orbitAngle -= 360f;
    }

    private void FollowTarget()
    {
        Vector3 orbitOffset = new Vector3(
            Mathf.Cos(orbitAngle * Mathf.Deg2Rad),
            0f,
            Mathf.Sin(orbitAngle * Mathf.Deg2Rad)
        ) * orbitRadius;

        Vector3 desiredPos =
            target.position
            - target.forward * followDistance
            + orbitOffset
            + Vector3.up * heightOffset;

        transform.position = Vector3.Lerp(
            transform.position,
            desiredPos,
            followSpeed * Time.deltaTime
        );
    }

    private void RotateToTarget()
    {
        Vector3 dir = target.position - transform.position;
        dir.y = 0f;

        if (dir.sqrMagnitude < 0.001f)
            return;

        Quaternion targetRot = Quaternion.LookRotation(dir);
        transform.rotation = Quaternion.Slerp(
            transform.rotation,
            targetRot,
            rotateSpeed * Time.deltaTime
        );
    }
}
