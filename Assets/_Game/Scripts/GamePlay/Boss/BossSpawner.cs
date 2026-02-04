using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BossSpawner : MonoBehaviour
{
    [SerializeField, Range(0, 5)] private int maxBoss = 3;
    [SerializeField] private List<BossController> bossPrefabs;
    [SerializeField] private Transform[] patrolPoints;
    [SerializeField] private BossAggroTrigger bossAggroTrigger;
    [SerializeField] private Transform bossParent;

    private void Start()
    {
        Spawn();
    }

    private void Spawn()
    {
        List<BossController> list = new List<BossController>(bossPrefabs);

        for(int i = maxBoss-1; i >= 0; i--)
        {
            if (i >= list.Count) break;

            int index = UnityEngine.Random.Range(0, list.Count);

            var boss =  Instantiate(list[index], bossParent);
            boss.SetPatrolPoints(patrolPoints);

            bossAggroTrigger.AddBoss(boss);
            list.RemoveAt(index);
        }
    }
}
