using System;
using System.Collections.Generic;
using System.Linq;
using Sirenix.OdinInspector;
using UnityEngine;

public class RoomVipManager : MonoBehaviour
{
    [SerializeField] private List<RoomVip> roomVips;

    private readonly HashSet<string> _roomVipUnlocks = new();

    private void Start()
    {
        if (roomVips == null) return;

        var roomvipUnlocks = DataManager.Instance.PlayerData.RoomVips;

        if (roomvipUnlocks != null && roomvipUnlocks.Count > 0)
        {
            foreach (var roomvipUnlockId in roomvipUnlocks)
            {
                _roomVipUnlocks.Add(roomvipUnlockId);
            }
        }

        foreach (var roomVip in roomVips)
        {
            roomVip.Init(_roomVipUnlocks.Contains(roomVip.RoomVipID));
        }
    }

#if UNITY_EDITOR
    [Button("Get RoomVip IDs")]
    private void GetRoomVipIDs()
    {
        roomVips = GetComponentsInChildren<RoomVip>().ToList();
        foreach (var roomVip in roomVips)
        {
            roomVip.SetRoomVipID(roomVip.transform.parent.name);
            UnityEditor.EditorUtility.SetDirty(roomVip);
        }
    }
#endif
    
}