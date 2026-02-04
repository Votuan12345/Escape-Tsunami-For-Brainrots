using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossAttackTrigger : AttackTrigger
{
    protected override void OnTriggerEnter(Collider other)
    {
        if(other.TryGetComponent(out ICharacterActor actor))
        {
            if(actor.CurrentActorZone == ActorZone.BossMap)
            {
                targets.Add(other.transform);
            }
        }
    }
}
