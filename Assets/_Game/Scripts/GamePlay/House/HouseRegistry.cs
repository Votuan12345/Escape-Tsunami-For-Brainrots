using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEngine;

public class HouseRegistry : MonoBehaviour
{
    [SerializeField] private List<HouseController> houses = new();
    [SerializeField] private BrainrotSpawnManager spawnManager;

    public BrainrotSpawnManager BrainrotSpawnManager => spawnManager;
    public List<HouseController> Houses => houses;

    [Button("Find Houses")]
    public void FindHouses()
    {
        houses.Clear();

        houses.AddRange(GetComponentsInChildren<HouseController>());
    }

    private void Start()
    {
        var dic = DataManager.Instance.HouseDatas;
        foreach (var house in houses)
        {
            if(dic.TryGetValue(house.HouseId, out HouseData data))
            {
                house.Init(data, this);
            }
        }
    }
}
