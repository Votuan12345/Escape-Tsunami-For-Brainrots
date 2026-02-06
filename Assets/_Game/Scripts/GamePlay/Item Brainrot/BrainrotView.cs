using Cysharp.Text;
using System.Collections;
using System.Collections.Generic;
using Sirenix.OdinInspector;
using TMPro;
using UnityEngine;

public class BrainrotView : MonoBehaviour
{
    [Header("Model")]
    [SerializeField] private GameObject parentOb;

    [Header("Name&Type")]
    [SerializeField] private GameObject name_TypeOb;
    [SerializeField] private TextMeshPro nameTxt;
    [SerializeField] private TextMeshPro typeTxt;

    [Header("Strength")]
    [SerializeField] private GameObject strengthOb;
    [SerializeField] private TextMeshPro weightTxt;

    [Header("Money")]
    [SerializeField] private GameObject moneyPerSecondOb;
    [SerializeField] private TextMeshPro moneyPerSecondTxt;

    [Header("LifeTime")]
    [SerializeField] private GameObject lifeTimeOb;
    [SerializeField] private TextMeshPro timerTxt;

    [Header("Color")]
    [SerializeField] private BrainrotColorConfig colorConfig;

    private WorldCounter worldCounter;
    private BrainrotController brainrot;
    private bool isStartTimer;
    
    public Vector3 LifeTimePos => lifeTimeOb != null ? lifeTimeOb.transform.position : Vector3.zero;

    private void Awake()
    {
        worldCounter = new WorldCounter(timerTxt);
    }

    public void Init(BrainrotController brainrot, string brainrotName, BrainrotRarity type, BrainrotVariant variant, float weight
        , float moneyPerSecond)
    {
        this.brainrot = brainrot;

        nameTxt.SetText(brainrotName);
        typeTxt.SetText(ZString.Concat(type));
        weightTxt.SetText(weight);

        ApplyColor(type, variant);

        using (var sb = MoneyFormatter.Format(Mathf.FloorToInt(moneyPerSecond), format: "0.0"))
        {
            sb.Append("/");
            sb.Append("s");

            moneyPerSecondTxt.SetText(sb);
        }
    }

    public void ResetView()
    {
        isStartTimer = false;
    }

    private void ApplyColor(BrainrotRarity rarity, BrainrotVariant variant)
    {
        if (colorConfig == null) return;

        nameTxt.color = colorConfig.GetNameColor(variant);
        typeTxt.color = colorConfig.GetTypeColor(rarity);
    }

    private void OnDisable()
    {
        worldCounter?.Stop();
    }

    public void ShowModelView(bool isShow)
    {
        if (parentOb.activeSelf != isShow)
        {
            parentOb.SetActive(isShow);
        }

        if (!isShow)
        {
            ShowLifeTime(false);
        }
    }

    public void ShowMoneyPerSecond(bool isShow)
    {
        if(moneyPerSecondOb.activeSelf != isShow)
            moneyPerSecondOb.SetActive(isShow);
    }

    public void ShowName_Type(bool isShow)
    {
        if (name_TypeOb.activeSelf != isShow)
            name_TypeOb.SetActive(isShow);
    }

    public void ShowStrength(bool isShow)
    {
        if (strengthOb.activeSelf != isShow)
            strengthOb.SetActive(isShow);
    }

    // ReSharper disable Unity.PerformanceAnalysis
    public void ShowLifeTime(bool isShow)
    {
        if (isShow)
        {
            if (!isStartTimer)
            {
                isStartTimer = true;
                lifeTimeOb.SetActive(true);
                worldCounter.Start(brainrot.Lifetime.RemainingTime, 0f, CounterMode.CountDown, CounterUnit.TimeSeconds);
            }
        }
        else
        {
            if (isStartTimer)
            {
                isStartTimer = false;
                lifeTimeOb.SetActive(false);
                worldCounter.Stop();
            }
        }
    }

    public void OptimizeView(bool optimize)
    {
        if(optimize) ShowModelView(false);
        else brainrot.FSM.CurrentState?.OnView();
    }
}
