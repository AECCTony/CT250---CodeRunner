
using UnityEngine;
using UnityEngine.InputSystem;

public class ShopInteraction : MonoBehaviour
{
    [Header("Shop UI")]
    [SerializeField] private GameObject shopUI;
    [SerializeField] private ShopManager shopManager;

    [Header("Player")]
    [SerializeField] private PlayerController playerController;
    [SerializeField] private Rigidbody2D playerRb;

    [Header("Book UI")]
    [SerializeField] private GameObject bookButton;

    private bool playerNearby = false;
    private bool shopOpened = false;
    private bool controllerWasEnabled = false;

    private ShopPromptFollower shopPrompt;

    // Chỉ cho phép một cửa hàng mở cùng lúc
    private static ShopInteraction activeShop;

    private void Awake()
    {
        FindReferences();
        FindBookButton();
    }

    private void Start()
    {
        // ShopUI được dùng chung
        if (shopUI != null)
            shopUI.SetActive(false);
    }

    // =========================
    // TỰ ĐỘNG TÌM THAM CHIẾU
    // =========================

    private void FindReferences()
    {
        GameObject player = GameObject.FindWithTag("Player");

        if (player != null)
        {
            playerController =
                player.GetComponent<PlayerController>();

            playerRb =
                player.GetComponent<Rigidbody2D>();
        }
        else
        {
            Debug.LogWarning("Không tìm thấy Player!");
        }

        // Tìm ShopManager kể cả khi ShopUI bị ẩn
        if (shopManager == null)
        {
            shopManager = FindAnyObjectByType<ShopManager>(
                FindObjectsInactive.Include
            );
        }

        if (shopManager != null)
        {
            shopUI = shopManager.gameObject;
        }
        else
        {
            Debug.LogWarning("Không tìm thấy ShopManager!");
        }

        if (shopPrompt == null)
        {
            shopPrompt =
                FindAnyObjectByType<ShopPromptFollower>();
        }
    }

    // =========================
    // TỰ ĐỘNG TÌM BOOK BUTTON
    // =========================

    private void FindBookButton()
    {
        if (bookButton != null)
            return;

        // Tìm theo tên GameObject trong Hierarchy
        bookButton = GameObject.Find("BookButton");

        if (bookButton == null)
        {
            Debug.LogWarning(
                "Không tìm thấy BookButton trong Scene!"
            );
        }
    }

    // =========================
    // XỬ LÝ PHÍM
    // =========================

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        // Khi Shop đang mở, chỉ xử lý ESC
        if (shopOpened)
        {
            if (Keyboard.current.escapeKey.wasPressedThisFrame)
                CloseShop();

            return;
        }

        // Nhấn E để mở Shop
        if (playerNearby &&
            activeShop == null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            OpenShop();
        }
    }

    // =========================
    // PLAYER ĐẾN GẦN SHOP
    // =========================

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;

            if (shopPrompt == null)
            {
                shopPrompt =
                    FindAnyObjectByType<ShopPromptFollower>();
            }

            if (activeShop == null)
                shopPrompt?.Show();
        }
    }

    // =========================
    // PLAYER RỜI SHOP
    // =========================

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
            shopPrompt?.Hide();
        }
    }

    // =========================
    // MỞ CỬA HÀNG
    // =========================

    public void OpenShop()
    {
        if (shopOpened || activeShop != null)
            return;

        // Tìm lại tham chiếu nếu cần
        if (shopUI == null ||
            shopManager == null ||
            playerController == null)
        {
            FindReferences();
        }

        if (shopUI == null ||
            shopManager == null ||
            playerController == null)
        {
            Debug.LogError(
                "Thiếu tham chiếu Shop hoặc Player!"
            );
            return;
        }

        // Đánh dấu Shop đang mở
        activeShop = this;
        shopOpened = true;

        // Ẩn lời nhắc nhấn E
        shopPrompt?.Hide();

        // Liên kết cửa hàng với ShopManager
        shopManager.SetCurrentShop(this);

        // Lưu trạng thái điều khiển
        controllerWasEnabled = playerController.enabled;

        // Khóa di chuyển
        playerController.enabled = false;

        // Dừng chuyển động Player
        if (playerRb != null)
            playerRb.linearVelocity = Vector2.zero;

        // Hiển thị Shop
        shopUI.SetActive(true);

        // Tự tìm BookButton trước khi ẩn
        FindBookButton();

        if (bookButton != null)
            bookButton.SetActive(false);

        Debug.Log("Shop opened: " + gameObject.name);
    }

    // =========================
    // ĐÓNG CỬA HÀNG
    // =========================

    public void CloseShop()
    {
        if (!shopOpened)
            return;

        shopOpened = false;

        // Khôi phục trạng thái điều khiển
        if (playerController != null)
            playerController.enabled = controllerWasEnabled;

        // Ẩn giao diện Shop
        if (shopUI != null)
            shopUI.SetActive(false);

        // Hiện lại nút mở sách
        if (bookButton != null)
            bookButton.SetActive(true);

        // Xóa trạng thái cửa hàng đang mở
        if (activeShop == this)
            activeShop = null;

        // Hiển thị lời nhắc nếu Player vẫn gần Shop
        if (playerNearby)
            shopPrompt?.Show();
        else
            shopPrompt?.Hide();

        Debug.Log("Shop closed: " + gameObject.name);
    }

    // =========================
    // SHOP BỊ TẮT BẤT NGỜ
    // =========================

    private void OnDisable()
    {
        if (activeShop == this)
        {
            // Khôi phục điều khiển Player
            if (playerController != null)
                playerController.enabled = controllerWasEnabled;

            // Ẩn ShopUI
            if (shopUI != null)
                shopUI.SetActive(false);

            // Hiện lại BookButton
            if (bookButton != null)
                bookButton.SetActive(true);

            activeShop = null;
            shopOpened = false;
        }
    }
    public void RefreshShopPrompt()
    {
        if (shopPrompt == null)
            shopPrompt = FindAnyObjectByType<ShopPromptFollower>();

        if (shopPrompt == null)
            return;

        if (playerNearby && activeShop == null)
            shopPrompt.Show();
        else
            shopPrompt.Hide();
    }
}
