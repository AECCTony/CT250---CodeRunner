using System.Collections;
using UnityEngine;

public class PlayerShield : MonoBehaviour
{
    public static PlayerShield Instance { get; private set; }

    public bool HasShield { get; private set; }

    [Header("Shield Hit Effect")]
    [SerializeField] private float flashDuration = 2f;
    [SerializeField] private float flashInterval = 0.1f;

    private SpriteRenderer playerSprite;
    private PlayerHealth playerHealthRef;
    private Coroutine flashCoroutine;

    private void Awake()
    {
        Instance = this;

        // Tim PlayerHealth de lay dung SpriteRenderer
        PlayerHealth playerHealth =
            GetComponent<PlayerHealth>();

        if (playerHealth == null)
        {
            playerHealth =
                GetComponentInParent<PlayerHealth>();
        }

        if (playerHealth == null)
        {
            playerHealth =
                FindFirstObjectByType<PlayerHealth>();
        }

        playerHealthRef = playerHealth;

        if (playerHealth != null)
        {
            playerSprite =
                playerHealth.GetComponent<SpriteRenderer>();

            if (playerSprite == null)
            {
                playerSprite =
                    playerHealth.GetComponentInChildren<SpriteRenderer>();
            }
        }

        if (playerSprite == null)
        {
            Debug.LogWarning(
                "PlayerShield: Khong tim thay SpriteRenderer cua Player!"
            );
        }
    }

    private void Start()
    {
        // Bat lai khien da so huu khi vao man moi / load game / choi lai man
        if (GameManager.Instance != null)
            GameManager.Instance.ApplyShieldToPlayer();
    }

    private void OnDestroy()
    {
        // Tranh Instance tro toi object da bi huy khi doi scene
        if (Instance == this)
            Instance = null;
    }

    public void ActivateShield()
    {
        bool wasActive = HasShield;

        HasShield = true;

        // Dong bo sang GameManager de luu qua man va vao file save
        if (GameManager.Instance != null)
            GameManager.Instance.SetShield(true);

        if (!wasActive)
            Debug.Log("Shield da kich hoat!");
    }

    public bool TryBlockDamage()
    {
        if (!HasShield)
            return false;

        // Mat Shield, khong tru tim
        HasShield = false;

        // Khien da vo -> GameManager khong con giu khien nua
        if (GameManager.Instance != null)
            GameManager.Instance.SetShield(false);

        Debug.Log("Shield da chan sat thuong!");

        // Am thanh bi thuong
        if (AudioManager.Instance != null)
        {
            AudioManager.Instance.PlayHurtSound();
        }

        // Nhap nhay giong khi mat tim
        if (flashCoroutine != null)
        {
            StopCoroutine(flashCoroutine);
        }

        flashCoroutine = StartCoroutine(FlashEffect());

        return true;
    }

    private IEnumerator FlashEffect()
    {
        if (playerSprite == null)
        {
            Debug.LogWarning(
                "Khong the chay Flash vi thieu SpriteRenderer!"
            );
            yield break;
        }

        float endTime = Time.time + flashDuration;

        // Dừng nhấp nháy nếu người chơi chết giữa chừng (vd: bị trừ máu bởi hố / boss ngay sau khi vỡ khiên),
        // tránh tranh chấp bật/tắt sprite với animation Die
        while (Time.time < endTime &&
               (playerHealthRef == null || !playerHealthRef.IsDead))
        {
            playerSprite.enabled = !playerSprite.enabled;

            yield return new WaitForSeconds(flashInterval);
        }

        playerSprite.enabled = true;
        flashCoroutine = null;
    }

    private void OnDisable()
    {
        if (playerSprite != null)
        {
            playerSprite.enabled = true;
        }

        flashCoroutine = null;
    }
}