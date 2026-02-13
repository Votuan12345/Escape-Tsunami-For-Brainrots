using UnityEngine;
using DG.Tweening;
using System;
using TMPro;

public class WaveEntity : MonoBehaviour
{
    [SerializeField] private float hitHorizontalForce = 300f;
    [SerializeField] private MeshRenderer meshRenderer;
    [SerializeField] private SpriteRenderer emojiRenderer;
    [SerializeField] private TextMeshPro nameWaveText;
    
    private Transform start;
    private Transform end;
    private float speed;
    private Tween moveTween;
    private Action<WaveEntity> releaseCallback;
    
    public void Init(
        string nameWave,
        Transform start,
        Transform end,
        float speed,
        Sprite iconEmoji,
        Material material,
        Action<WaveEntity> onRelease)
    {
        this.start = start;
        this.end = end;
        this.speed = speed;
        this.releaseCallback = onRelease;
        
        if(meshRenderer != null) meshRenderer.sharedMaterial = material;
        if(emojiRenderer != null) emojiRenderer.sprite = iconEmoji;
        if(nameWaveText != null) nameWaveText.text = nameWave;
        
        transform.position = start.position;
        PlayMove();
    }

    private void PlayMove()
    {
        float distance = Mathf.Abs(start.position.x - end.position.x);
        float duration = distance / speed;

        moveTween = transform.DOMoveX(end.position.x, duration)
            .SetEase(Ease.Linear)
            .SetUpdate(UpdateType.Normal)
            .OnComplete(ReleaseSelf);
    }

    private void ReleaseSelf()
    {
        moveTween?.Kill();
        releaseCallback?.Invoke(this);
    }

    public void ForceRelease()
    {
        moveTween?.Kill();
        releaseCallback?.Invoke(this);
    }

    private void OnDisable()
    {
        moveTween?.Kill();
    }

    private void OnTriggerEnter(Collider other)
    {
        if(!other.TryGetComponent(out ICharacterActor actor)) return;
        if (!other.TryGetComponent(out IHitReceiver hit)) return;
        
        if(actor.CurrentActorZone != ActorZone.BossMap) return;
        
        hit.ApplyHit(new HitInfo(-transform.forward, hitHorizontalForce, 0f, null, true));
    }
}