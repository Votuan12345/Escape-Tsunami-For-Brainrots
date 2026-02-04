using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(menuName = "DataConfig/Ranking/Flag Database")]
public class FlagDatabase : ScriptableObject
{
    [System.Serializable]
    public class Entry
    {
        public string id;
        public Sprite sprite;
    }

    [SerializeField] private Sprite playerBg;
    [SerializeField] private Sprite npcBg;
    [SerializeField] private List<Entry> flags;

    private Dictionary<string, Sprite> _map;

    public Sprite PlayerBg => playerBg;
    public Sprite NpcBg => npcBg;
    public void Build()
    {
        if (_map != null)
            return;

        _map = new Dictionary<string, Sprite>();
        foreach (var f in flags)
        {
            if (!string.IsNullOrEmpty(f.id))
                _map[f.id] = f.sprite;
        }
    }

    public Sprite Get(string id)
    {
        if (string.IsNullOrEmpty(id))
            return null;

        if (_map == null)
            Build();

        return _map.TryGetValue(id, out var sprite) ? sprite : null;
    }
}
