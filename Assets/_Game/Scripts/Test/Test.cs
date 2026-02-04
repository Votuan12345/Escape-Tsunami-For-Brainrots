using Sirenix.OdinInspector;
using UnityEngine;

public class Test : MonoBehaviour
{
    // 0000001 => 0000010 => 0000100 => 0001000 => 0010000 => 0100000
    // 1 << 0 = 1 layer 0; 1 << 1 = 10 layer 1; 1 << 2 =, 100 layer 2, 1 << 4 = 10000 layer 4, 1 << 5 = 100000 layer 5
    public LayerMask layerMask = 1 << 0;
    
    [Button("<< Bit")]
    private void DichBitTrai(int a, int b)
    {
        Debug.Log(a << b);
    }
    
    [Button(">> Bit")]
    private void DichBitPhai(int a, int b)
    {
        Debug.Log(a >> b);
    }
    
    [Button(">> Bit")]
    private void Layer()
    {
        Debug.Log(LayerMask.LayerToName(2).ToCharArray());
    }
}
