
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

    private bool playerNearby = false;
    private bool shopOpened = false;
    private bool controllerWasEnabled = false;

    private ShopPromptFollower shopPrompt;

    // Chỉ cho phép một cửa hàng mở cùng lúc
    private static ShopInteraction activeShop;

    private void Awake()
    {
        FindReferences();
    }

    private void Start()
    {
        // Chỉ có một ShopUI dùng chung
        if (shopUI != null)
            shopUI.SetActive(false);
    }

    // =========================
    // TỰ ĐỘNG TÌM THAM CHIẾU
    // =========================

    private void FindReferences()
    {
        // Tìm Player theo Tag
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
            shopManager =
                FindFirstObjectByType<ShopManager>(
                    FindObjectsInactive.Include
                );
        }

        // ShopManager nằm trên ShopUI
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
            shopPrompt = FindFirstObjectByType<ShopPromptFollower>();
        }
    }

    private void Update()
    {
        if (Keyboard.current == null) return;

        if (shopOpened)
        {
            if (Keyboard.current.escapeKey.wasPressedThisFrame)
                CloseShop();

            return;
        }

        if (playerNearby &&
            activeShop == null &&
            Keyboard.current.eKey.wasPressedThisFrame)
        {
            OpenShop();
        }
    }

    private void OnTriggerEnter2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = true;

            if (shopPrompt == null)
                shopPrompt = FindFirstObjectByType<ShopPromptFollower>();

            if (activeShop == null)
                shopPrompt?.Show();
        }
    }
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

        // Tìm lại nếu chưa có tham chiếu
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
            Debug.LogError("Thiếu tham chiếu Shop hoặc Player!");
            return;
        }

        activeShop = this;
        shopOpened = true;

        shopPrompt?.Hide();

        shopManager.SetCurrentShop(this);

        controllerWasEnabled = playerController.enabled;
        playerController.enabled = false;

        if (playerRb != null)
            playerRb.linearVelocity = Vector2.zero;

        shopUI.SetActive(true);

        Debug.Log("Shop opened: " + gameObject.name);
    }

    // =========================
    // ĐÓNG CỬA HÀNG
    // =========================

    public void CloseShop()
    {
        if (!shopOpened) return;

        shopOpened = false;

        // Khôi phục điều khiển nhân vật
        if (playerController != null)
            playerController.enabled = controllerWasEnabled;

        if (shopUI != null)
            shopUI.SetActive(false);

        if (activeShop == this)
            activeShop = null;

        if (playerNearby)
            shopPrompt?.Show();
        else
            shopPrompt?.Hide();

        Debug.Log("Shop closed: " + gameObject.name);
    }

    private void OnDisable()
    {
        // Nếu Shop bị tắt khi đang mở
        if (activeShop == this)
        {
            if (playerController != null)
                playerController.enabled = controllerWasEnabled;

            if (shopUI != null)
                shopUI.SetActive(false);

            activeShop = null;
            shopOpened = false;
        }
    }
}
