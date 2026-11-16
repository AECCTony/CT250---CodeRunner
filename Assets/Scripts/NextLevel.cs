using UnityEngine;
using UnityEngine.SceneManagement;
public class NextLevel : MonoBehaviour
{
    public string nextLevelName;

    public void LoadNextLevel()
    {
        // Lưu chip và điểm hiện có làm mốc cho màn sau
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SaveProgress();
            GameManager.Instance.SaveGame(SceneManager.GetActiveScene().buildIndex + 1, -1);
        }
            
        SceneManager.LoadScene(nextLevelName);
    }

    private void OnTriggerEnter2D(Collider2D collision)
    {
        if (collision.CompareTag("Player"))
        {
            LoadNextLevel();
        }
    }
}