using Sirenix.OdinInspector;
using System.Collections.Generic;
using UnityEditor;
using UnityEngine;

public class VariantRoot : MonoBehaviour
{
    [SerializeField] private BrainrotVariant variant;
    [SerializeField] private List<BrainrotItemUI> list;
    [SerializeField] private Sprite sprite;

    private Dictionary<string, BrainrotItemUI> items = new();

    public RectTransform RectTransform { get; private set; }
    public BrainrotVariant Variant => variant;
    public List<BrainrotItemUI> BrainrotItemUIs => list;
    public Dictionary<string, BrainrotItemUI> Items => items;

    public Sprite Bg => sprite;

    private void Awake()
    {
        RectTransform = GetComponent<RectTransform>();
    }

    public void Init(BrainrotCollectionPanel brainrotCollectionPanel)
    {
        foreach (var item in list)
        {
            if (!items.ContainsKey(item.Id))
            {
                items[item.Id] = item;
                //item.Init(brainrotCollectionPanel.Collecteds.Contains(item.Id),
                //    brainrotCollectionPanel);
            }
        }
    }

    public void UpdateBrainrotCollected(string id)
    {
        if(items.TryGetValue(id, out BrainrotItemUI item))
        {
            item.Unlock();
        }
    }

#if UNITY_EDITOR
    public void DestroyItem()
    {
        for (int i = transform.childCount - 1; i >= 0; i--)
        {
            DestroyImmediate(transform.GetChild(i).gameObject, true);
        }

        EditorUtility.SetDirty(this);
    }

    [Button("Find Items")]
    public void FindItems()
    {
        list = new List<BrainrotItemUI>();

        list.AddRange(GetComponentsInChildren<BrainrotItemUI>());

        EditorUtility.SetDirty(this);
    }
#endif
}
