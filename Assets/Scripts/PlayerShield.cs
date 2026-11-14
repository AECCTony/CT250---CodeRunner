using UnityEngine;

public class PlayerShield : MonoBehaviour
{
    public static PlayerShield Instance { get; private set; }

    public bool HasShield { get; private set; }

    private void Awake()
    {
        Instance = this;
    }

    public void ActivateShield()
    {
        HasShield = true;
        Debug.Log("Khiên đã được kích hoạt!");
    }

    public bool TryBlockDamage()
    {
        if (!HasShield)
            return false;

        HasShield = false;
        Debug.Log("Khiên đã chặn 1 lần sát thương!");

        return true;
    }
}
