using UnityEngine;

public class NpcIntentResolver
{
    private readonly NpcController npc;

    public NpcIntentResolver(NpcController npc)
    {
        this.npc = npc;
    }

    public CharacterIntentData Resolve()
    {
        // 1. Hard override: Hit / Stun
        if (npc.FSM.CurrentState is NpcHitState)
            return default;

        // 2. Hard override: Attack
        if (npc.FSM.CurrentState is NpcAttackState)
        {
            return default;
        }

        // 3. Resolve by current goal
        return npc.Brain.CurrentGoal switch
        {
            NpcGoal.PickOutsideAndBringHome => ResolvePickOutsideAndBringHome(),
            NpcGoal.SellSlot => ResolveSellSlot(),
            NpcGoal.Wander => ResolveWander(),
            _ => default
        };
    }

    // =====================================================
    // GOAL: PickOutsideAndBringHome
    // Phase handled here: HOLD
    // =====================================================
    private CharacterIntentData ResolvePickOutsideAndBringHome()
    {
        var brainrot = npc.Blackboard.TargetOutsideBrainrot;

        if (brainrot == null)
        {
            npc.AbortCurrentGoal();
            return default;
        }

        if (!npc.CarryController.HasBrainrot)
        {
            if (!brainrot.CanPick())
            {
                npc.AbortCurrentGoal();
                return default;
            }

            if (!npc.Blackboard.HasSetOutsideTarget)
            {
                npc.Blackboard.HasSetOutsideTarget = true;
                npc.SetMoveTarget(brainrot.transform.position);
            }

            if (npc.HasReachedTarget())
            {
                if (brainrot != npc.InteractDetector.CurrentTarget)
                {
                    npc.AbortCurrentGoal();
                    return default;
                }
            }

            if (npc.InteractDetector.CurrentTarget == null)
            {
                return default;
            }

            if (npc.InteractDetector.CurrentTarget != brainrot)
            {
                return default;
            }

            return new CharacterIntentData
            {
                Intent = CharacterIntent.Hold
            };
        }
        else
        {
            if (!npc.CarryController.CurrentBrainrot.gameObject.activeSelf)
            {
                npc.CarryController.Drop();
                npc.ActionController.EndCurrent();
                npc.InteractDetector.ClearCurrentTarget();
                npc.AbortCurrentGoal();
                return default;
            }

            if (!npc.Blackboard.HasSetHomeTarget)
            {
                npc.Blackboard.HasSetHomeTarget = true;
                npc.SetMoveTarget(npc.House.transform.position);
            }

            return default;
        }
    }
    
    // ReSharper disable Unity.PerformanceAnalysis
    private CharacterIntentData ResolveSellSlot()
    {
        var slot = npc.Blackboard.TargetSellSlot;
        if (slot is null)
        {
            npc.AbortCurrentGoal();
            return default;
        }

        if (!npc.Blackboard.HasSetSlotSellTarget)
        {
            npc.Blackboard.HasSetSlotSellTarget = true;
            if (slot.Floor == HouseFloor.Floor1)
            {
                npc.SetMoveTarget(slot.SellPos);
            }
            else
            {
                npc.SetMoveTarget(slot.House.transform.position);
            }

            return default;
        }

        if (slot.Floor == HouseFloor.Floor1)
        {
            if(npc.CurrentSellSlot == slot)
            {
                npc.TrySell();
                npc.AbortCurrentGoal();
                return default;
            }

            if(npc.HasReachedTarget() && (npc.CurrentSellSlot == null || npc.CurrentSellSlot != slot))
            {
                npc.AbortCurrentGoal();
                return default;
            }
        }
        else
        {
            if (npc.HasReachedTarget())
            {
                npc.TrySellOnTheFloor(slot);
                npc.AbortCurrentGoal();
            }
        }

        return default;
    }

    // Wanner
    private CharacterIntentData ResolveWander()
    {
        npc.CombatScanner.Tick();

        if (npc.Blackboard.CombatTarget != null &&
        !npc.Blackboard.HasValidCombatTarget())
        {
            npc.Blackboard.ClearCombatTarget();
            npc.AbortCurrentGoal();
            return default;
        }

        if (npc.WanderPointManager == null)
        {
            npc.AbortCurrentGoal();
            return default;
        }

        if (!npc.Blackboard.HasSetWanderTarget)
        {
            npc.Blackboard.HasSetWanderTarget = true;

            if (npc.WanderPointManager.TryGetRandomPosition(out Vector3 target))
            {
                npc.SetMoveTarget(target);
                return default;
            }
            else
            {
                npc.AbortCurrentGoal();
                return default;
            }
        }

        if (npc.HasReachedTarget())
        {
            npc.AbortCurrentGoal();
        }

        return default;
    }

}
