using UnityEngine;

public class BackgroundPersist : MonoBehaviour
{
    private static BackgroundPersist instance;

    void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
            return;
        }

        instance = this;
        DontDestroyOnLoad(gameObject);
    }
}