using UnityEngine;
using UnityEngine.SceneManagement;

public class PauseMenu : MonoBehaviour
{
    public static PauseMenu Instance { get; private set; }
    public static bool IsPaused { get; private set; }

    [SerializeField] private GameObject SettingPanel;
    [SerializeField] private GameObject PausePanel;

    private void Awake()
    {
        // A pause menu already exists: this one is a duplicate, remove it
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject); // this object must be a ROOT object (the Canvas)
    }

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    private void Start()
    {
        ResetState();
    }

    // Start() only runs once on a persistent object, so reset on every scene load
    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        if (Instance != this) return;
        ResetState();
    }

    private void ResetState()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        //AudioListener.pause = false;
        PausePanel.SetActive(false);
        SettingPanel.SetActive(false);
    }

    public void Pause()
    {
        IsPaused = true;
        Time.timeScale = 0f;
        //AudioListener.pause = true;
        PausePanel.SetActive(true);
    }

    public void Continue()
    {
        IsPaused = false;
        Time.timeScale = 1f;
        //AudioListener.pause = false;
        PausePanel.SetActive(false);
        SettingPanel.SetActive(false);
    }

    // Called by the player on Esc / P
    public void TogglePause()
    {
        // If settings is open, Esc goes back to the pause panel instead
        if (IsPaused && SettingPanel.activeSelf)
        {
            Back();
            return;
        }

        if (IsPaused) Continue();
        else Pause();
    }

    public void ReturnMenu()
    {
        ResetState(); // unpause and hide panels so the Main Menu isn't frozen or covered
        SceneManager.LoadScene("Main Menu");
    }

    public void Settings()
    {
        SettingPanel.SetActive(true);
        PausePanel.SetActive(false);
    }

    // Hook this to a "Back" button inside the settings panel
    public void Back()
    {
        SettingPanel.SetActive(false);
        PausePanel.SetActive(true);
    }

    public void Exit()
    {
        Application.Quit();
    }
}