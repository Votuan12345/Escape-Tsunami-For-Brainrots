using UnityEngine;
using System.Collections.Generic;

public class TutorialArrow : MonoBehaviour
{
    [Header("References")]
    [SerializeField] private Transform player;
    [SerializeField] private Transform arrowRoot;
    [SerializeField] private GameObject arrowPrefab;

    [Header("Settings")]
    [SerializeField] private float spacing = 0.8f;
    [SerializeField] private float heightOffset = 0.3f;
    [SerializeField] private float arrowScale = 0.25f;
    [SerializeField] private int maxArrowCount = 20;
    [SerializeField] private float stopDistance = 0.5f;

    private Transform target;
    private readonly List<GameObject> arrows = new();

    // ===============================
    // PUBLIC API
    // ===============================

    public void PointTo(Transform newTarget)
    {
        target = newTarget;

        if (target == null)
            Hide();
        else
            Show();
    }

    public void Show()
    {
        gameObject.SetActive(true);
    }

    public void Hide()
    {
        DisableAllArrows();
        gameObject.SetActive(false);
    }

    // ===============================
    // UPDATE
    // ===============================

    void LateUpdate()
    {
        if (target == null || player == null)
            return;

        UpdateArrows();
    }

    // ===============================
    // CORE LOGIC
    // ===============================

    private void UpdateArrows()
    {
        Vector3 start = player.position;
        Vector3 end = target.position;

        Vector3 dir = end - start;
        dir.y = 0f;

        float distance = dir.magnitude;

        if (distance <= stopDistance)
        {
            DisableAllArrows();
            return;
        }

        // Position + rotate root
        transform.position = start + Vector3.up * heightOffset;
        transform.rotation = Quaternion.LookRotation(dir.normalized);

        int arrowCount = Mathf.Clamp(
            Mathf.FloorToInt(distance / spacing),
            0,
            maxArrowCount
        );

        EnsureArrowCount(arrowCount);

        for (int i = 0; i < arrowCount; i++)
        {
            var arrow = arrows[i];
            arrow.SetActive(true);

            arrow.transform.localPosition = new Vector3(0f, 0f, (i + 1) * spacing);
            arrow.transform.localScale = Vector3.one * arrowScale;
        }

        for (int i = arrowCount; i < arrows.Count; i++)
        {
            arrows[i].SetActive(false);
        }
    }

    // ===============================
    // POOL
    // ===============================

    private void EnsureArrowCount(int count)
    {
        while (arrows.Count < count)
        {
            var go = Instantiate(arrowPrefab, arrowRoot);
            arrows.Add(go);
        }
    }

    private void DisableAllArrows()
    {
        foreach (var a in arrows)
            a.SetActive(false);
    }
}
