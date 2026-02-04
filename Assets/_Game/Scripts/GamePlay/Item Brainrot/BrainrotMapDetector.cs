using UnityEngine;

public class BrainrotMapDetector : MonoBehaviour
{
    private BrainrotController brainrot;

    private int zoneCounter;

    public void Init(BrainrotController brainrot)
    {
        this.brainrot = brainrot;
    }

    public void ResetMapDetector(int zoneCounter)
    {
        this.zoneCounter = zoneCounter;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(GameConst.MapZoneTag)) return;

        zoneCounter++;
        if (zoneCounter == 1)
        {
            brainrot.OnEnterMap();
        }
        else zoneCounter = 1;
    }

    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag(GameConst.MapZoneTag)) return;

        zoneCounter--;
        if (zoneCounter <= 0)
        {
            zoneCounter = 0;
            brainrot.OnExitMap();
        }
    }
}
