using UnityEngine;
using UnityEngine.SceneManagement;
public class portal : MonoBehaviour
{
    public string winscene;
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.gameObject.tag == "Player")
        {
            if (GameManager.Instance != null)
                GameManager.Instance.SaveProgress();

            SceneManager.LoadScene(winscene);
        }
    }
}
