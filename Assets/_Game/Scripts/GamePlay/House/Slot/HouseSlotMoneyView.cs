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
        if (!houseSlot.House.IsPlayerHome || !slot.IsOccupied)
        {
            this.enabled = false;
        }
    }

    public void BrainrotPlaced(HouseSlot houseSlot)
    {
        lastDisplayValue = int.MinValue;
        this.brainrot = houseSlot.CurrentBrainrot;

        if (slot.House.IsPlayerHome)
        {
            if(this.enabled == false) this.enabled = true;
            text.SetText("");
            if (!text.gameObject.activeSelf) text.gameObject.SetActive(true);
        }
    }

    public void RemoveBrainrot(HouseSlot houseSlot)
    {
        this.brainrot = null;
        lastDisplayValue = int.MinValue;

        if (slot.House.IsPlayerHome)
        {
            text.SetText("");
            if (text.gameObject.activeSelf) text.gameObject.SetActive(false);

            if(this.enabled == true) this.enabled = false;
        }
    }

    private void Update()
    {
        if (brainrot == null) return;
        if (!slot.House.IsPlayerHome) return;

        UpdateMoneyText();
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
}
