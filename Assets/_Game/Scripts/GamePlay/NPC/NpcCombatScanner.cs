using UnityEngine;

public class NpcCombatScanner
{
    private readonly NpcController npc;
    private readonly NpcBlackboard blackboard;

    private float scanTimer;
    private static readonly Collider[] scanBuffer = new Collider[20];

    public float ScanInterval { get; }
    public float ScanRadius { get; }
    public LayerMask LayerMask { get; }
    public NpcCombatScanner(
        NpcController npc,
        NpcBlackboard blackboard,
        float scanRadius,
        float scanInterval,
        LayerMask targetLayer
    )
    {
        this.npc = npc;
        this.blackboard = blackboard;
        ScanRadius = scanRadius;
        ScanInterval = scanInterval;
        LayerMask = targetLayer;
    }

    public void Tick()
    {
        if (blackboard.CombatTarget != null)
            return;

        scanTimer -= Time.deltaTime;
        if (scanTimer > 0f)
            return;

        scanTimer = ScanInterval;

        TryScan();
    }

    private void TryScan()
    {
        //Collider[] hits = Physics.OverlapSphere(
        //    npc.transform.position,
        //    ScanRadius, 
        //    LayerMask
        //);

        int count = Physics.OverlapSphereNonAlloc(
            npc.transform.position,
            ScanRadius,
            scanBuffer,
            LayerMask
        );

        ICharacterActor bestTarget = null;
        float bestSqrDist = float.MaxValue;

        for (int i = 0; i < count; i++)
        {
            var hit = scanBuffer[i];

            if (!hit.TryGetComponent<ICharacterActor>(out var actor))
                continue;

            if (!IsValidTarget(actor))
                continue;

            float sqrDist = (actor.Transform.position - npc.transform.position).sqrMagnitude;
            if (sqrDist < bestSqrDist)
            {
                bestSqrDist = sqrDist;
                bestTarget = actor;
            }
        }

        if (bestTarget != null)
        {
            blackboard.SetCombatTarget(bestTarget);
        }
    }

    private bool IsValidTarget(ICharacterActor actor)
    {
        if (actor == null)
            return false;

        if (actor.Transform == npc.transform)
            return false;

        if (actor.CurrentActorZone == ActorZone.HouseInterior)
            return false;

        return true;
    }
}
