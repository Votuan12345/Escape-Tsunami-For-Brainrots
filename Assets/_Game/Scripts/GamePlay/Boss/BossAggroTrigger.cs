using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine;

public class BossAggroTrigger : MonoBehaviour
{
    [SerializeField, ReadOnly]
    private List<BossController> bosses = new();

    private readonly List<Transform> npcTargets = new();
    private Transform playerTarget;

    #region Register

    public void AddBoss(BossController boss)
    {
        if (boss == null || bosses.Contains(boss))
            return;

        boss.OnWakeUp += HandleBossWakeUp;
        bosses.Add(boss);
    }

    private void HandleBossWakeUp(BossController boss)
    {
        if (boss == null || playerTarget == null)
            return;

        BossController bestBoss = FindClosestBoss(playerTarget.position);
        if (bestBoss == null)
            return;

        if (bestBoss != boss)
            return;

        if (boss.CurrentTarget == playerTarget)
            return;

        boss.SetTarget(playerTarget);
    }


    #endregion

    #region Trigger

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(GameConst.PlayerTag))
        {
            OnPlayerEnter(other.transform);
            return;
        }

        if (other.CompareTag(GameConst.NPCTag))
        {
            OnNpcEnter(other.transform);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(GameConst.PlayerTag))
        {
            OnPlayerExit(other.transform);
            return;
        }

        if (other.CompareTag(GameConst.NPCTag))
        {
            OnNpcExit(other.transform);
        }
    }

    #endregion

    #region Player Logic

    private void OnPlayerEnter(Transform player)
    {
        playerTarget = player;

        BossController closestBoss = FindClosestBoss(player.position);
        if (closestBoss == null)
            return;

        closestBoss.SetTarget(player);
    }

    private void OnPlayerExit(Transform player)
    {
        if (playerTarget != player)
            return;

        playerTarget = null;

        foreach (var boss in bosses)
        {
            if (boss.CurrentTarget == player)
            {
                boss.ClearTarget();
            }
        }
    }

    #endregion

    #region NPC Logic

    private void OnNpcEnter(Transform npc)
    {
        if (npcTargets.Contains(npc))
            return;

        npcTargets.Add(npc);
        AssignNpcTargets();
    }

    private void OnNpcExit(Transform npc)
    {
        if (!npcTargets.Remove(npc))
            return;

        foreach (var boss in bosses)
        {
            if (boss.CurrentTarget == npc)
            {
                boss.ClearTarget();
            }
        }

        AssignNpcTargets();
    }

    private void AssignNpcTargets()
    {
        if (npcTargets.Count == 0)
            return;

        var usedNpcs = new HashSet<Transform>();

        foreach (var boss in bosses)
        {
            if (boss.CurrentTarget != null &&
                boss.CurrentTarget.CompareTag(GameConst.PlayerTag))
                continue;

            if (boss.CurrentTarget != null)
            {
                usedNpcs.Add(boss.CurrentTarget);
                continue;
            }

            Transform npc = FindClosestAvailableNpc(boss.transform.position, usedNpcs);
            if (npc == null)
                continue;

            boss.SetTarget(npc);
            usedNpcs.Add(npc);
        }
    }

    #endregion

    #region Helpers

    private BossController FindClosestBoss(Vector3 pos)
    {
        BossController closestAggroBoss = null;
        BossController closestAnyBoss = null;

        float minAggroSqrDist = float.MaxValue;
        float minAnySqrDist = float.MaxValue;

        foreach (var boss in bosses)
        {
            if (boss == null)
                continue;

            float sqrDist = (boss.transform.position - pos).sqrMagnitude;

            if (sqrDist < minAnySqrDist)
            {
                minAnySqrDist = sqrDist;
                closestAnyBoss = boss;
            }

            if (boss.CanAggro && sqrDist < minAggroSqrDist)
            {
                minAggroSqrDist = sqrDist;
                closestAggroBoss = boss;
            }
        }

        return closestAggroBoss != null
            ? closestAggroBoss
            : closestAnyBoss;
    }


    private Transform FindClosestAvailableNpc(Vector3 bossPos, HashSet<Transform> used)
    {
        Transform closest = null;
        float minSqrDist = float.MaxValue;

        foreach (var npc in npcTargets)
        {
            if (npc == null || used.Contains(npc))
                continue;

            float sqrDist = (npc.position - bossPos).sqrMagnitude;
            if (sqrDist < minSqrDist)
            {
                minSqrDist = sqrDist;
                closest = npc;
            }
        }

        return closest;
    }

    #endregion
}
