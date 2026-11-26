using UnityEngine;

public class BookToggleUI : MonoBehaviour
{
    [Header("Book UI - tự tìm nếu chưa gán")]
    [SerializeField] private GameObject bookPanel;

    private PlayerController playerController;
    private Rigidbody2D playerRb;
    private bool bookOpened;
    private bool controllerWasEnabled;

    private ShopPromptFollower shopPrompt;
    private void Awake()
    {
        FindReferences();
    }

    private void Start()
    {
        if (bookPanel != null)
            bookPanel.SetActive(false);
    }

    private void FindReferences()
    {
        if (bookPanel == null)
        {
            BookManager manager = FindFirstObjectByType<BookManager>(
                FindObjectsInactive.Include);
            if (manager != null) bookPanel = manager.gameObject;
        }

        if (playerController == null)
        {
            GameObject player = GameObject.FindGameObjectWithTag("Player");
            if (player != null)
            {
                playerController = player.GetComponent<PlayerController>();
                playerRb = player.GetComponent<Rigidbody2D>();
            }
        }
    }

    public void OpenBook()
    {
        if (bookOpened) return;
        FindReferences();
        if (bookPanel == null)
        {
            Debug.LogWarning("Không tìm thấy BookPanel chứa BookManager!");
            return;
        }

        if (playerController != null)
        {
            controllerWasEnabled = playerController.enabled;
            playerController.enabled = false;
        }

        if (playerRb != null)
            playerRb.linearVelocity = new Vector2(0f, playerRb.linearVelocity.y);

        bookPanel.SetActive(true);
        bookOpened = true;
        shopPrompt = FindAnyObjectByType<ShopPromptFollower>();

        if (shopPrompt != null)
            shopPrompt.Hide();
        BookUnlockManager.Instance?.RefreshChapterButtons();
    }

    public void CloseBook()
    {
        if (!bookOpened) return;
        if (bookPanel != null) bookPanel.SetActive(false);
        bookOpened = false;
        ShopInteraction[] shops =
            FindObjectsByType<ShopInteraction>(
                FindObjectsSortMode.None
            );

        foreach (ShopInteraction shop in shops)
        {
            shop.RefreshShopPrompt();
        }
        if (playerController != null)
            playerController.enabled = controllerWasEnabled;
    }
}
