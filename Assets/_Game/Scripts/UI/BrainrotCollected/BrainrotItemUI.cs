using Cysharp.Text;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class BrainrotItemUI : MonoBehaviour
{
    [SerializeField] private Image bg;
    [SerializeField] private Image icon;
    [SerializeField] private TextMeshProUGUI nameTxt;
    [SerializeField] private TextMeshProUGUI moneyPerSecTxt;
    [SerializeField] private Button button;
    [SerializeField] private GameObject clickedOb;

    public BrainrotDataSO Data { get; private set; }
    public string Id => Data.Id;
    public Sprite Icon => Data.Icon;
    public bool IsUnlock { get; private set; }

    private BrainrotCollectionPanel panel;

    private void Awake()
    {
        button.onClick.AddListener(OnClick);
    }

    public void Setup(BrainrotDataSO data)
    {
        Data = data;

        icon.sprite = data.Icon;
        nameTxt.SetText(data.DisplayName);

        using (var sb = MoneyFormatter.Format(
            Mathf.FloorToInt(data.MoneyPerSecond), format: "0"))
        {
            sb.Append("/s");
            moneyPerSecTxt.SetText(sb);
        }
    }

    public void Init(bool unlocked, Sprite bgSprite, BrainrotCollectionPanel panel)
    {
        this.panel = panel;
        IsUnlock = unlocked;

        bg.sprite = bgSprite;

        UpdateUI();
        clickedOb.SetActive(false);
    }

    public void Unlock()
    {
        IsUnlock = true;
        UpdateUI();
    }

    private void UpdateUI()
    {
        icon.color = IsUnlock ? Color.white : Color.black;
    }

    private void OnClick()
    {
        if (!IsUnlock) return;

        clickedOb.SetActive(true);
        panel.ShowPreview(this);
    }

    public void Cancel()
    {
        clickedOb.SetActive(false);
    }
}
