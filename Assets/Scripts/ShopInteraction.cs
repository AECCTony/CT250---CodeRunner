
using UnityEngine;
using UnityEngine.InputSystem;

public class ShopInteraction : MonoBehaviour
{
    [Header("Shop UI")]
    [SerializeField] private GameObject shopUI;

    [Header("Player")]
    [SerializeField] private MonoBehaviour playerController;
    [SerializeField] private Rigidbody2D playerRb;

    private bool playerNearby;
    private bool shopOpened;
    private bool controllerWasEnabled;

    private void Start()
    {
        if (shopUI != null)
            shopUI.SetActive(false);
    }

    private void Update()
    {
        if (Keyboard.current == null)
            return;

        if (shopOpened)
        {
            if (Keyboard.current.escapeKey.wasPressedThisFrame)
                CloseShop();

            return;
        }

        if (playerNearby &&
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
        }
    }

    private void OnTriggerExit2D(Collider2D other)
    {
        if (other.CompareTag("Player"))
        {
            playerNearby = false;
        }
    }

    public void OpenShop()
    {
        if (shopOpened || shopUI == null)
            return;

        shopOpened = true;

        shopUI.SetActive(true);

        if (playerController != null)
        {
            controllerWasEnabled = playerController.enabled;
            playerController.enabled = false;
        }

        if (playerRb != null)
            playerRb.linearVelocity = Vector2.zero;

        Debug.Log("Shop opened");
    }

    public void CloseShop()
    {
        if (!shopOpened)
            return;

        shopOpened = false;

        if (shopUI != null)
            shopUI.SetActive(false);

        if (playerController != null)
            playerController.enabled = controllerWasEnabled;

        Debug.Log("Shop closed");
    }
}
