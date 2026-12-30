using UnityEngine;

[DisallowMultipleComponent]
[RequireComponent(typeof(RectTransform))]
public sealed class FallingCoinUI : MonoBehaviour
{
    [SerializeField, Min(0f)] private float fallSpeed = 100f;
    [SerializeField] private float rotationSpeed = 25f;
    [SerializeField, Min(0f)] private float respawnPadding = 40f;
    [SerializeField] private bool randomizeHorizontalPosition = true;

    private RectTransform coinRect;
    private RectTransform movementBounds;

    private void Awake()
    {
        coinRect = (RectTransform)transform;
        movementBounds = coinRect.parent as RectTransform;
    }

    private void Update()
    {
        if (movementBounds == null || movementBounds.rect.width <= 0f || movementBounds.rect.height <= 0f)
            return;

        Vector2 position = coinRect.anchoredPosition;
        position.y -= fallSpeed * Time.unscaledDeltaTime;
        coinRect.anchoredPosition = position;
        coinRect.Rotate(0f, 0f, rotationSpeed * Time.unscaledDeltaTime);

        float scaledHeight = coinRect.rect.height * Mathf.Abs(coinRect.localScale.y);
        float coinTop = position.y + (1f - coinRect.pivot.y) * scaledHeight;
        if (coinTop >= movementBounds.rect.yMin - respawnPadding)
            return;

        RespawnAboveScreen(position);
    }

    private void RespawnAboveScreen(Vector2 position)
    {
        float scaledWidth = coinRect.rect.width * Mathf.Abs(coinRect.localScale.x);
        float scaledHeight = coinRect.rect.height * Mathf.Abs(coinRect.localScale.y);

        position.y = movementBounds.rect.yMax + respawnPadding + coinRect.pivot.y * scaledHeight;
        if (randomizeHorizontalPosition)
        {
            float minimumX = movementBounds.rect.xMin + coinRect.pivot.x * scaledWidth;
            float maximumX = movementBounds.rect.xMax - (1f - coinRect.pivot.x) * scaledWidth;
            position.x = Random.Range(minimumX, maximumX);
        }

        coinRect.anchoredPosition = position;
    }

    private void OnValidate()
    {
        fallSpeed = Mathf.Max(0f, fallSpeed);
        respawnPadding = Mathf.Max(0f, respawnPadding);
    }
}
