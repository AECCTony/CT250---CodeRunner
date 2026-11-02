using UnityEngine;
using UnityEngine.SceneManagement;
public class NextLevel : MonoBehaviour
{
    public string nextLevelName;


    public void LoadNextLevel()
    {
        SceneManager.LoadScene(nextLevelName);
    }
    private void OnTriggerEnter2D(Collider2D collision)
    {
        // Check if the object entering the trigger is the player
        if (collision.CompareTag("Player"))
        {
            LoadNextLevel();
        }
    }
}
