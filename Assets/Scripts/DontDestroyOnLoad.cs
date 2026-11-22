using UnityEngine;

public class DontDestroyOnLoadMultiple : MonoBehaviour
{
    [Tooltip("Objects that should persist between scenes")]
    [SerializeField] private GameObject[] objectsToKeep;

    private static DontDestroyOnLoadMultiple instance;

    private void Awake()
    {
        // Prevent duplicates when the scene is reloaded
        if (instance != null && instance != this)
        {
            // Destroy the duplicate objects too, not just this script
            foreach (GameObject obj in objectsToKeep)
            {
                if (obj != null) Destroy(obj);
            }
            Destroy(gameObject);
            return;
        }

        instance = this;

        foreach (GameObject obj in objectsToKeep)
        {
            if (obj == null) continue;

            // DontDestroyOnLoad only works on root objects
            obj.transform.SetParent(null);
            DontDestroyOnLoad(obj);
        }

        DontDestroyOnLoad(gameObject);
    }
}