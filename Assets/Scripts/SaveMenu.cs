using UnityEngine;
using UnityEngine.SceneManagement;

public class SaveMenu : MonoBehaviour
{
    public void ReturnMenu()
    {
        SceneManager.LoadScene("Main Menu");
        //Time.timeScale = 1;
    }
}
