using UnityEngine;
using UnityEngine.SceneManagement;

public class NextLevel : MonoBehaviour
{
    public string nextLevelName;

    public void LoadNextLevel()
    {
        // Tránh gọi nhiều lần khi đang chuyển cảnh
        if (SceneController.Instance != null && SceneController.Instance.IsLoading) return;

        // Lưu chip và điểm hiện có làm mốc cho màn sau
        if (GameManager.Instance != null)
        {
            GameManager.Instance.SaveProgress();
            GameManager.Instance.SaveGame(SceneManager.GetActiveScene().buildIndex + 1, -1);
        }

        if (SceneController.Instance != null)
            SceneController.Instance.LoadScene(nextLevelName);
        else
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