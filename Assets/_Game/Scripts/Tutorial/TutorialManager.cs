using Game.Player;
using UnityEngine;

public enum TutorialStep
{
    None,
    GoToBrainrot,
    GoToHouse,
    Done
}

public class TutorialManager : MonoBehaviour
{
    [SerializeField] private TutorialArrow arrow;
    [SerializeField] private BrainrotSpawnManager spawnManager;
    [SerializeField] private PlayerController player;
    [SerializeField] private Transform playerHouse;

    private TutorialStep step;

    private BrainrotController currentTarget;

    private float findTargetCooldown = 0f;
    private const float FIND_TARGET_INTERVAL = 0.5f;

    void Start()
    {
        if (DataManager.Instance.PlayerData.TutorialPickupBrainrotDone)
        {
            step = TutorialStep.Done;
            arrow.Hide();
            gameObject.SetActive(false);
            return;
        }
        
        StartGoToBrainrot();
    }

    void Update()
    {
        if (step == TutorialStep.GoToBrainrot)
        {
            if (currentTarget == null)
            {
                findTargetCooldown -= Time.deltaTime;
                if (findTargetCooldown <= 0f)
                {
                    FindNearestBrainrot();
                    findTargetCooldown = FIND_TARGET_INTERVAL;
                }
                return;
            }
            arrow.PointTo(currentTarget.transform);
        }
        else if (step == TutorialStep.GoToHouse)
        {
            arrow.PointTo(playerHouse);
        }
    }

    #region Steps

    void StartGoToBrainrot()
    {
        step = TutorialStep.GoToBrainrot;
        FindNearestBrainrot();
        arrow.Show();
    }

    void StartGoToHouse()
    {
        step = TutorialStep.GoToHouse;
        arrow.Show();
    }

    void FinishTutorial()
    {
        step = TutorialStep.Done;
        arrow.Hide();
        DataManager.Instance.PlayerData.TutorialPickupBrainrotDone = true;
        
        if(currentTarget != null) currentTarget.Events.OnInvalidated -= OnResetBrainrot;
        gameObject.SetActive(false);
    }

    public void CheckBrainrotNpcPick(BrainrotController brainrot)
    {
        if (step == TutorialStep.Done) return;
        if (brainrot == null) return;
        
        if (currentTarget == brainrot) FindNearestBrainrot();
    }
    #endregion

    #region Helpers

    private void FindNearestBrainrot()
    {
        // Unsubscribe from previous target
        if(currentTarget != null)
            currentTarget.Events.OnInvalidated -= OnResetBrainrot;
        
        // Find new target
        currentTarget = GetNearestTo(player.transform.position);
        
        // Subscribe to new target
        if(currentTarget != null)
            currentTarget.Events.OnInvalidated += OnResetBrainrot;
    }

    private BrainrotController GetNearestTo(Vector3 position)
    {
        BrainrotController nearest = null;
        float minDistSqr = float.MaxValue;

        foreach (var b in spawnManager.BrainrotActives)
        {
            if (b == null) continue;
            if(currentTarget != null && b == currentTarget) continue;
            if(!b.gameObject.activeSelf) continue;
            
            float distSqr = (b.transform.position - position).sqrMagnitude;
            if (distSqr < minDistSqr)
            {
                minDistSqr = distSqr;
                nearest = b;
            }
        }

        return nearest;
    }

    #endregion

    #region Events

    public void OnResetBrainrot(BrainrotController brainrot)
    {
        if (step == TutorialStep.Done) return;
        
        if (brainrot == currentTarget)
        {
            if (!brainrot.IsSecured)
            {
                FindNearestBrainrot();
                step = TutorialStep.GoToBrainrot;
            }
        }
    }

    public void OnDropBrainrot()
    {
        if (step == TutorialStep.Done) return;

        step = TutorialStep.GoToBrainrot;
    }

    public void OnBrainrotPicked(BrainrotController brainrot)
    {
        if (step != TutorialStep.GoToBrainrot) return;

        StartGoToHouse();
    }

    public void OnBrainrotPlacedToHouse()
    {
        if (step != TutorialStep.GoToHouse) return;
        FinishTutorial();
    }

    #endregion
}
