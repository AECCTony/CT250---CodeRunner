
using UnityEngine;
using TMPro;

public class ItemNameMarquee : MonoBehaviour
{
    [SerializeField] private TMP_Text nameText;
    [SerializeField] private float speed = 35f;
    [SerializeField] private float pauseTime = 1f;

    private RectTransform textRect;
    private RectTransform viewportRect;

    private float textWidth;
    private float viewportWidth;
    private float startX;
    private float endX;
    private float waitTimer;

    private bool isScrolling;

    private void OnEnable()
    {
        Invoke(nameof(Setup), 0.1f);
    }

    private void OnDisable()
    {
        CancelInvoke();
        isScrolling = false;
    }

    private void Setup()
    {
        if (nameText == null)
            nameText = GetComponent<TMP_Text>();

        if (nameText == null)
            return;

        textRect = nameText.rectTransform;
        viewportRect = textRect.parent as RectTransform;

        if (viewportRect == null)
            return;

        nameText.textWrappingMode = TextWrappingModes.NoWrap;
        nameText.enableAutoSizing = false;

        nameText.ForceMeshUpdate();

        textWidth = nameText.preferredWidth;
        viewportWidth = viewportRect.rect.width;

        // Căn giữa theo viewport
        textRect.anchorMin = new Vector2(0.5f, 0.5f);
        textRect.anchorMax = new Vector2(0.5f, 0.5f);
        textRect.pivot = new Vector2(0.5f, 0.5f);

        textRect.SetSizeWithCurrentAnchors(
            RectTransform.Axis.Horizontal,
            Mathf.Max(textWidth, viewportWidth)
        );

        if (textWidth <= viewportWidth)
        {
            isScrolling = false;
            nameText.alignment = TextAlignmentOptions.Center;

            textRect.anchoredPosition = Vector2.zero;
            return;
        }

        isScrolling = true;
        nameText.alignment = TextAlignmentOptions.Center;

        startX = (textWidth - viewportWidth) / 2f;
        endX = -startX;

        textRect.anchoredPosition = new Vector2(startX, 0);

        waitTimer = 0.5f;
    }

    private void Update()
    {
        if (!isScrolling || textRect == null)
            return;

        if (waitTimer > 0)
        {
            waitTimer -= Time.deltaTime;
            return;
        }

        Vector2 position = textRect.anchoredPosition;
        position.x -= speed * Time.deltaTime;

        if (position.x <= endX)
        {
            position.x = startX;
            waitTimer = pauseTime;
        }

        textRect.anchoredPosition = position;
    }
}
