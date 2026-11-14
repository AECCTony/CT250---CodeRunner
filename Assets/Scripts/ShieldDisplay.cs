using UnityEngine;
using UnityEngine.UI;

public class ShieldDisplay : MonoBehaviour
{
    [Header("Shield UI")]
    [SerializeField] private Image shieldIcon;

    private void Update()
    {
        if (shieldIcon == null) return;

        bool hasShield =
            PlayerShield.Instance != null &&
            PlayerShield.Instance.HasShield;

        shieldIcon.enabled = hasShield;
    }
}
