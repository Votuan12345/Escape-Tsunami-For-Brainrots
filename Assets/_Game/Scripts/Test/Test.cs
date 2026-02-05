using System;
using Sirenix.OdinInspector;
using UnityEngine;
using UnityEngine.AI;

public class Test : MonoBehaviour
{
    [SerializeField] private Transform endPoint;
    private NavMeshAgent npc;

    private void Awake()
    {
        npc = GetComponent<NavMeshAgent>();
    }

    private void Start()
    {
        LookAtEndPoint();
    }

    [Button("Look At End Point")]
    private void LookAtEndPoint()
    {
        npc.SetDestination(endPoint.position);
    }
}
