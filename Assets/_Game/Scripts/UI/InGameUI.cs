using Game.Input;
using TMPro;
using UnityEngine;
using UnityEngine.UI;
using Cysharp.Text;

public class InGameUI : MonoBehaviour
{
    private enum ActionButtonType
    {
        None,
        Hold,
        Steal,
        Drop,
        Sell
    }

    private ActionButtonType _currentAction = ActionButtonType.None;

    [SerializeField] private PlayerInputHandler playerInputHandler;

    [Header("Buttons")]
    [SerializeField] private Button attackButton;
    [SerializeField] private Button jumpButton;
    [SerializeField] private Button holdButton;
    [SerializeField] private Button stealButton;
    [SerializeField] private Button dropButton;
    [SerializeField] private Button sellButton;
    [SerializeField] private Button brainrotCollectedButton;
    [SerializeField] private Button rankingButton;
    [SerializeField] private Button settingButton;
    [SerializeField] private Button inventoryButton;
    [SerializeField] private Button outfitButton;
    [SerializeField] private Button adsBuffCoinButton;

    [Header("Text")]
    [SerializeField] private TextMeshProUGUI priceBrainrotTxt;
    [SerializeField] private TextMeshProUGUI rankTxt;
    [SerializeField] private TextMeshProUGUI remainingTimeTxt;

    private WorldCounter worldCounter;
    private int _lastPrice = -1;

    private void Awake()
    {
        worldCounter = new WorldCounter(remainingTimeTxt, 1f);
    }

    private void Start()
    {
        attackButton?.onClick.AddListener(playerInputHandler.OnAttackButtonClick);
        jumpButton?.onClick.AddListener(playerInputHandler.OnJumpButtonClick);
        holdButton?.onClick.AddListener(playerInputHandler.OnHoldButtonClick);
        stealButton?.onClick.AddListener(playerInputHandler.OnStealButtonClick);
        dropButton?.onClick.AddListener(playerInputHandler.OnDropButtonClick);
        sellButton?.onClick.AddListener(playerInputHandler.OnSellButtonClick);

        rankingButton?.onClick.AddListener(OnClickRanking);
        brainrotCollectedButton?.onClick.AddListener(OnClickBrainrotCollected);
        settingButton?.onClick.AddListener(OnClickSetting);
        inventoryButton?.onClick.AddListener(OnClickInventory);
        outfitButton?.onClick.AddListener(OnClickOutFit);
        adsBuffCoinButton?.onClick.AddListener(OnClickAdsBuffCoin);
    }

    public void UpdateUI(
        bool canHold,
        bool canDrop,
        bool canSell,
        int priceBrainrot)
    {
        if (canSell)
        {
            if (_lastPrice != priceBrainrot)
            {
                _lastPrice = priceBrainrot;

                using (var sb = MoneyFormatter.Format(priceBrainrot, "$ ", format: "0.0"))
                {
                    priceBrainrotTxt.SetText(sb);
                }
            }


            ShowAction(ActionButtonType.Sell);
            return;
        }

        if (canDrop)
        {
            ShowAction(ActionButtonType.Drop);
            return;
        }
        
        if (canHold)
        {
            ShowAction(ActionButtonType.Hold);
            return;
        }

        HideCurrentAction();
    }


    private void HideAllActionButtons()
    {
        holdButton.gameObject.SetActive(false);
        stealButton.gameObject.SetActive(false);
        dropButton.gameObject.SetActive(false);
        sellButton.gameObject.SetActive(false);
    }

    private void ShowAction(ActionButtonType action)
    {
        if (_currentAction == action)
            return; 

        HideCurrentAction();

        _currentAction = action;

        switch (action)
        {
            case ActionButtonType.Hold:
                holdButton.gameObject.SetActive(true);
                break;

            case ActionButtonType.Steal:
                stealButton.gameObject.SetActive(true);
                break;

            case ActionButtonType.Drop:
                dropButton.gameObject.SetActive(true);
                break;

            case ActionButtonType.Sell:
                sellButton.gameObject.SetActive(true);
                break;
        }
    }

    private void HideCurrentAction()
    {
        switch (_currentAction)
        {
            case ActionButtonType.Hold:
                holdButton.gameObject.SetActive(false);
                break;

            case ActionButtonType.Steal:
                stealButton.gameObject.SetActive(false);
                break;

            case ActionButtonType.Drop:
                dropButton.gameObject.SetActive(false);
                break;

            case ActionButtonType.Sell:
                sellButton.gameObject.SetActive(false);
                break;
        }

        _currentAction = ActionButtonType.None;
    }

    private void OnClickBrainrotCollected()
    {
        UIManager.Instance.BrainrotCollectionPanel.Show(true);
        UIManager.Instance.PlaySFXButton();
    }

    private void OnClickRanking()
    {
        UIManager.Instance.RankingPanel.Show(true);
        UIManager.Instance.PlaySFXButton();
    }

    private void OnClickSetting()
    {
        UIManager.Instance.SettingUI.Show(true);
        UIManager.Instance.PlaySFXButton();
    }

    private void OnClickInventory()
    {
        UIManager.Instance.InventoryPanel.Show(true);
        UIManager.Instance.PlaySFXButton();
    }

    private void OnClickOutFit()
    {
        UIManager.Instance.OutfitPanel.Show(true);
        UIManager.Instance.PlaySFXButton();
    }

    private void OnClickAdsBuffCoin()
    {
        AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxBoosterX2Money);
        if (ManagerAds.ins != null)
        {
            ManagerAds.ins.ShowRewarded((x) =>
            {
                adsBuffCoinButton.interactable = false;
                StartAdsBuffCoinTimer();
            });
        }
        else
        {
            adsBuffCoinButton.interactable = false;
            StartAdsBuffCoinTimer();
        }
    }

    public void UpdateRankUI(int playerRank)
    {
        rankTxt.SetText(ZString.Concat("#", playerRank));
    }

    public void EnableAttackButton(bool enable)
    {
        if (attackButton.gameObject.activeSelf != enable)
        {
            attackButton.gameObject.SetActive(enable);
        }
    }

    private void StartAdsBuffCoinTimer()
    {
        remainingTimeTxt.gameObject.SetActive(true);
        GameManager.Instance.AddBuffCoin(100); // + 100% buff coin
        worldCounter.Start(120, 0, CounterMode.CountDown, CounterUnit.TimeMMSS, onCompleted: () =>
        {
            GameManager.Instance.RemoveBuffCoin(100); // - 100% buff coin
            adsBuffCoinButton.interactable = true;
            remainingTimeTxt.gameObject.SetActive(false);
        });
    }
}
