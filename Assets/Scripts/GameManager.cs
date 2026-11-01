using UnityEngine;
using TMPro;
public class GameManager : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI chipText;
    private int chipcount = 0;
    private int score = 0;
    void Start()
    {
        UpdateChip();
        UpdateScore();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void PickChip(int points)
    {
        chipcount++;
        score += points;
        UpdateChip();
        UpdateScore();
    }
    private void UpdateChip()
    {
        chipText.text = chipcount.ToString();
    }
    private void UpdateScore()
    {
        // Update the score display here if you have one
    }
}
