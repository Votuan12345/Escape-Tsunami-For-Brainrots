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

    // out map
    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag(GameConst.OutMapTag)) return;

        zoneCounter++;
        if (zoneCounter == 1)
        {
            brainrot.OnExitMap();
        }
        else zoneCounter = 1;
    }

    // in map
    private void OnTriggerExit(Collider other)
    {
        if (!other.CompareTag(GameConst.OutMapTag)) return;

        zoneCounter--;
        if (zoneCounter <= 0)
        {
            zoneCounter = 0;
            brainrot.OnEnterMap();
        }
    }
}
