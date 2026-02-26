using UnityEngine;
using UnityEngine.Profiling;
using System.Linq;

public class RuntimeDebugLogger : MonoBehaviour
{
    public float logInterval = 5f;

    private float timer;

    void Start()
    {
        DontDestroyOnLoad(gameObject);

        Debug.Log("===== DEVICE INFO =====");
        Debug.Log("Device Model: " + SystemInfo.deviceModel);
        Debug.Log("OS: " + SystemInfo.operatingSystem);
        Debug.Log("CPU: " + SystemInfo.processorType);
        Debug.Log("RAM: " + SystemInfo.systemMemorySize + " MB");
        Debug.Log("GPU: " + SystemInfo.graphicsDeviceName);
        Debug.Log("GPU Memory: " + SystemInfo.graphicsMemorySize + " MB");
        Debug.Log("=======================");
    }

    void Update()
    {
        timer += Time.deltaTime;

        if (timer >= logInterval)
        {
            timer = 0f;
            LogStats();
        }
    }

    void LogStats()
    {
        long allocated = Profiler.GetTotalAllocatedMemoryLong() / 1048576;
        long reserved = Profiler.GetTotalReservedMemoryLong() / 1048576;
        long mono = Profiler.GetMonoUsedSizeLong() / 1048576;
        long gfx = Profiler.GetAllocatedMemoryForGraphicsDriver() / 1048576;

        float fps = 1f / Time.deltaTime;

        // Đếm brainrot trong scene
        var brainrots = FindObjectsOfType<BrainrotController>(true); // true = include inactive
        int total = brainrots.Length;
        int active = brainrots.Count(b => b.gameObject.activeInHierarchy);

        Debug.Log(
            $"[RUNTIME] " +
            $"Alloc: {allocated}MB | " +
            $"Res: {reserved}MB | " +
            $"Mono: {mono}MB | " +
            $"Gfx: {gfx}MB | " +
            $"FPS: {Mathf.RoundToInt(fps)} | " +
            $"Brainrot: {active}/{total}"
        );
    }
}