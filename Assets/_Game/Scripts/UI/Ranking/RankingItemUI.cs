using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class RankingItemUI : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI rankTxt;
    [SerializeField] private TextMeshProUGUI nameTxt;
    [SerializeField] private TextMeshProUGUI cupTxt;
    [SerializeField] private Image bgImage;

    public void Bind(int rank, RankingEntry data, Sprite bg)
    {
        rankTxt.text = rank.ToString();
        nameTxt.text = data.isPlayer ? "You" : data.name;
        cupTxt.text = data.cup.ToString();

        bgImage.sprite = bg;

        //highlight.SetActive(data.isPlayer);
    }
}
