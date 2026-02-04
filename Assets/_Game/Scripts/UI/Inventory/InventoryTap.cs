using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class InventoryTap : MonoBehaviour
{
    [SerializeField] private Image bgImg;
    [SerializeField] private Button tapButton;
    [SerializeField] private InventoryType type;
    [SerializeField] private InventoryPanel panel;
    [SerializeField] private Sprite clickSprite;
    [SerializeField] private Sprite noClickSprite;

    public InventoryType Type => type;

    private void Start()
    {
        tapButton.onClick.AddListener(OnClick);
    }

    private void OnClick()
    {
        if (panel.CurrentTap != this)
        {
            panel.ShowCategory(this);
            UIManager.Instance.PlaySFXButton();
        }
    }

    public void ShowOutline(bool isShow)
    {
        bgImg.sprite = isShow ? clickSprite : noClickSprite;
    }
}
