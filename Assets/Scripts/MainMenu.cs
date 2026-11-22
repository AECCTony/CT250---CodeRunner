using UnityEngine;
using UnityEngine.SceneManagement;
public class MainMenu : MonoBehaviour
{
    [SerializeField] private GameObject MenuPanel;
    [SerializeField] private GameObject SettingPanel;
    [SerializeField] private GameObject LeaderboardPanel;
    void Start()
    {
        //SettingPanel.SetActive(false);
        //LeaderboardPanel.SetActive(false);
    }
    public void StartGame()
    {
        SceneManager.LoadScene("Save");
    }
    public void QuitGame()
    {
        Application.Quit();
    }
    public void ReturnMenu()
    {
        SceneManager.LoadScene("Main Menu");
        //Time.timeScale = 1;
    }
    public void LeaderBoard()
    {
        LeaderboardPanel.SetActive(true);
        MenuPanel.SetActive(false);
    }
    public void Settings()
    {
        SettingPanel.SetActive(true);
        MenuPanel.SetActive(false);
    }
    public void Return()
    {
        SettingPanel.SetActive(false);
        LeaderboardPanel.SetActive(false);
        MenuPanel.SetActive(true);
    }

}
