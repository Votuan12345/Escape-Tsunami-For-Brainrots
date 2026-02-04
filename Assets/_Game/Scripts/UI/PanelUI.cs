using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
using DG.Tweening;

public class PanelUI : MonoBehaviour
{
    [SerializeField] protected Button exitButton;

    protected virtual void Start()
    {
        if (exitButton != null)
        {
            exitButton.onClick.AddListener(OnClickExitButton);
        }
    }

    protected virtual void OnDestroy()
    {
        if (exitButton != null)
        {
            exitButton.onClick.RemoveListener(OnClickExitButton);
        }
    }

    public virtual void Show(bool isShow)
    {
        gameObject.SetActive(isShow);

        if (isShow)
        {
            UIManager.Instance.PauseAdsTimer();
            AudioManager.Instance.PlaySFX(AudioManager.Instance.sfxPopupOpen);
        }
        else UIManager.Instance.ResumeAdsTimer();
    }

    protected void OnClickExitButton()
    {
        UIManager.Instance.PlaySFXButton();
        Show(false);
    }
}