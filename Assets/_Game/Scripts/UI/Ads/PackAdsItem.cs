using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PackAdsItem : MonoBehaviour
{
    [SerializeField] private int rewardCount;
    [SerializeField] private GameObject outline;
    [SerializeField] private Transform arrowPoint;
    
    public int RewardCount => rewardCount;
    public Vector3 ArrowPos => arrowPoint.position;

    public void Show(bool isShow)
    {
        outline.SetActive(isShow);
    }
}
