using Cysharp.Text;
using TMPro;
using UnityEngine;

public class HouseSlotMoneyView : MonoBehaviour
{
    [SerializeField] private TextMeshPro text;

    private BrainrotController brainrot;
    private HouseSlot slot;
    private int lastDisplayValue = int.MinValue;

    public void Init(HouseSlot houseSlot, BrainrotController brainrot)
    {
        this.slot = houseSlot;
        this.brainrot = brainrot;

        houseSlot.OnBrainrotPlaced += BrainrotPlaced;
        houseSlot.OnBrainrotRemoved += RemoveBrainrot;

        text.gameObject.SetActive(houseSlot.House.IsPlayerHome && slot.IsOccupied);
        this.enabled = false;
    }

    public void BrainrotPlaced(HouseSlot houseSlot)
    {
        lastDisplayValue = int.MinValue;

        // Unsub
        UnsubscribeMoney();

        this.brainrot = houseSlot.CurrentBrainrot;

        if (slot.House.IsPlayerHome)
        {
            text.SetText("");
            text.gameObject.SetActive(true);

            // Subscribe 
            if (this.brainrot != null)
                this.brainrot.Money.OnMoneyChanged += UpdateMoneyText;
        }
    }

    public void RemoveBrainrot(HouseSlot houseSlot)
    {
        UnsubscribeMoney();

        this.brainrot = null;
        lastDisplayValue = int.MinValue;

        if (slot.House.IsPlayerHome)
        {
            text.SetText("");
            text.gameObject.SetActive(false);
        }
    }

    private void UpdateMoneyText()
    {
        float rawMoney = slot.SlotData.GeneratedMoney;

        if (brainrot != null)
            rawMoney += brainrot.Money.CurrentMoney - slot.LastCommittedMoney;

        int displayValue = Mathf.FloorToInt(rawMoney);

        if (displayValue == lastDisplayValue)
            return;

        lastDisplayValue = displayValue;

        using (var sb = MoneyFormatter.Format(displayValue, displayValue > 0 ? "Collect\n$" : "$", format: "0.0"))
        {
            text.SetText(sb);
        }
    }

    private void UnsubscribeMoney()
    {
        if (brainrot != null)
            brainrot.Money.OnMoneyChanged -= UpdateMoneyText;
    }

    private void OnDestroy()
    {
        UnsubscribeMoney();
        if (slot != null)
        {
            slot.OnBrainrotPlaced -= BrainrotPlaced;
            slot.OnBrainrotRemoved -= RemoveBrainrot;
        }
    }
}
