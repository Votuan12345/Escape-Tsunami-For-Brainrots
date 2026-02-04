using UnityEngine;
using UnityEngine.UI;

public class BrainrotVariantTab : MonoBehaviour
{
    [SerializeField] private BrainrotVariant variant;
    [SerializeField] private BrainrotCollectionPanel panel;
    [SerializeField] private Button tapButton;
    [SerializeField] private Image btnImg;
    [SerializeField] private Sprite onTapSprite;
    [SerializeField] private Sprite offTapSprite;

    public BrainrotVariant Variant => variant;

    private void Start()
    {
        tapButton.onClick.AddListener(() =>
        {
            AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxButton);
            panel.ShowVariant(variant, this);
        });
    }

    public void ShowOnTap(bool onTap)
    {
        btnImg.sprite = onTap ? onTapSprite : offTapSprite;
    }
}
