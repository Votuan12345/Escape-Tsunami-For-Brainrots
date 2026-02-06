using System.Collections.Generic;
using UnityEngine;

[System.Serializable]
public class WaveConfig
{
    public string nameWave;
    public float speed = 5f;
    public List<Sprite> iconEmojis;
    public Material material;
}