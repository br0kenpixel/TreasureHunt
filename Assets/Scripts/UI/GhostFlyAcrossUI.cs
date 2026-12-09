using UnityEngine;

[RequireComponent(typeof(RectTransform))]
public sealed class GhostFlyAcrossUI : MonoBehaviour
{
    [SerializeField, Min(0.1f)] private float duration = 4f;
    [SerializeField, Min(0f)] private float edgePadding = 20f;
    [SerializeField, Min(0f)] private float bobHeight = 12f;
    [SerializeField, Min(0f)] private float bobFrequency = 0.8f;

    private RectTransform ghost;
    private float baseY, startX, endX, elapsed;
    private bool playing;

    private void Awake()
    {
        ghost = (RectTransform)transform;
        baseY = ghost.anchoredPosition.y;
    }

    private void OnEnable() => Play();

    [ContextMenu("Replay flight")]
    public void Play()
    {
        if (ghost == null) Awake();
        if (!(ghost.parent is RectTransform parent)) return;

        float anchorX = parent.rect.xMin + parent.rect.width *
            Mathf.Lerp(ghost.anchorMin.x, ghost.anchorMax.x, ghost.pivot.x);
        float halfWidth = ghost.rect.width * ghost.localScale.x;

        startX = parent.rect.xMin - halfWidth - edgePadding - anchorX;
        endX = parent.rect.xMax + halfWidth + edgePadding - anchorX;
        elapsed = 0f;
        playing = true;
    }

    private void Update()
    {
        if (!playing) return;

        elapsed += Time.deltaTime;
        float t = Mathf.Clamp01(elapsed / duration);

        ghost.anchoredPosition = new Vector2(
            Mathf.Lerp(startX, endX, t),
            baseY + Mathf.Sin(elapsed * bobFrequency * Mathf.PI * 2f) * bobHeight);

        if (t >= 1f) playing = false;
    }
}