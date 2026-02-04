using UnityEngine;

public class CharacterClimbDetector : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform origin;
 
    [Header("Detect")]
    [SerializeField] private float checkDistance = 0.4f;
    [SerializeField] private float maxFacingAngle = 35f;
    [SerializeField] private LayerMask ladderLayer = 1 << 6;

    [Header("Debug")]
    [SerializeField] private bool drawGizmos = true;

    public bool TryDetectClimb(
        Transform character,
        out ClimbInfo info)
    {
        info = default;
        
        if (!Physics.Raycast(
                origin.position,
                character.forward,
                out RaycastHit hit,
                checkDistance,
                ladderLayer,
                QueryTriggerInteraction.Ignore))
            return false;
        
        Vector3 ladderForward = -hit.normal;
        float angle = Vector3.Angle(character.forward, ladderForward);
        if (angle > maxFacingAngle)
            return false;

        info = new ClimbInfo
        {
            ladder = hit.collider.transform,
            enterPoint = hit.point,
            ladderUp = Vector3.up,
            ladderForward = ladderForward
        };

        return true;
    }

#if UNITY_EDITOR
    private void OnDrawGizmos()
    {
        if (!drawGizmos || origin == null) return;

        Gizmos.color = Color.green;
        Gizmos.DrawLine(
            origin.position,
            origin.position + transform.forward * checkDistance
        );

        Gizmos.DrawWireSphere(
            origin.position + transform.forward * checkDistance,
            0.05f
        );
    }
#endif
}