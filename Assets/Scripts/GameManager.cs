using UnityEngine;
using TMPro;
using UnityEngine.InputSystem;

public class GameManager : MonoBehaviour
{
    private int score = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    [SerializeField] private TextMeshProUGUI scoreText;
    void Start()
    {
        UpdateScore(); 
    }

    void Update()
    {
    }

    public void AddScore(int points)
    {
        score += points;       
        UpdateScore();       
    }

    private void UpdateScore()
    {
        scoreText.text = score.ToString(); 
    }
}
