using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UpgradeStrengthTrigger : MonoBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag(GameConst.PlayerTag))
        {
            UIManager.Instance.StrengthPanel.Show(true);
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag(GameConst.PlayerTag))
        {
            UIManager.Instance.StrengthPanel.Show(false);
        }
    }
}
