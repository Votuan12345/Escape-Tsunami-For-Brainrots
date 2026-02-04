using TMPro;
using UnityEngine;

public class SettingUI : PanelUI
{
    [Header("Switch Buttons")]
    [SerializeField] private SwitchButtonUI soundButton;
    [SerializeField] private SwitchButtonUI musicButton;
    [SerializeField] private SwitchButtonUI vibrateButton;
    [SerializeField] private TextMeshProUGUI versionTxt;

    private PlayerData PlayerData => DataManager.Instance.PlayerData;

    protected override void Start()
    {
        base.Start();
        RegisterEvents();

        versionTxt.SetText("Version " + Application.version);
    }

    protected override void OnDestroy()
    {
        base.OnDestroy();
        UnregisterEvents();
    }

    public void Init()
    {
        // Set state WITHOUT animation
        soundButton.SetState(PlayerData.IsSoundOn, false);
        musicButton.SetState(PlayerData.IsMusicOn, false);
        vibrateButton.SetState(PlayerData.IsVibrateOn, false);
    }

    private void RegisterEvents()
    {
        soundButton.OnValueChanged += OnSoundChanged;
        musicButton.OnValueChanged += OnMusicChanged;
        vibrateButton.OnValueChanged += OnVibrateChanged;
    }

    private void UnregisterEvents()
    {
        soundButton.OnValueChanged -= OnSoundChanged;
        musicButton.OnValueChanged -= OnMusicChanged;
        vibrateButton.OnValueChanged -= OnVibrateChanged;
    }

    #region Callbacks

    private void OnSoundChanged(bool isOn)
    {
        AudioManager.Instance.SetSound(isOn);
    }

    private void OnMusicChanged(bool isOn)
    {
        AudioManager.Instance.SetMusic(isOn);
    }

    private void OnVibrateChanged(bool isOn)
    {
        GameManager.Instance.VibrationManager.VibateChanged(isOn);
    }

    #endregion
}
