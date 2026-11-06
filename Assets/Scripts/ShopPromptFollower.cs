
using UnityEngine;

public class ShopPromptFollower : MonoBehaviour
{
    [Header("Position")]
    [SerializeField] private Vector3 offset =
        new Vector3(0f, 1.5f, 0f);

    private Transform player;
    private CanvasGroup canvasGroup;

    private void Awake()
    {
        canvasGroup = GetComponentInChildren<CanvasGroup>();

        if (canvasGroup == null)
        {
            Debug.LogError("Chưa thêm CanvasGroup vào PromptCanvas!");
            return;
        }

        Hide();
    }

    private void LateUpdate()
    {
        if (player == null)
        {
            GameObject obj = GameObject.FindGameObjectWithTag("Player");

            if (obj != null)
                player = obj.transform;
        }

        if (player != null)
        {
            transform.position = new Vector3(
                player.position.x + offset.x,
                player.position.y + offset.y,
                -2f
            );
        }
    }

    public void Show()
    {
        if (canvasGroup == null) return;

        canvasGroup.alpha = 1f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }

    public void Hide()
    {
        if (canvasGroup == null) return;

        canvasGroup.alpha = 0f;
        canvasGroup.interactable = false;
        canvasGroup.blocksRaycasts = false;
    }
}
