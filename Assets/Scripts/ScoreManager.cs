using UnityEngine;
using TMPro;

public class ScoreManager : MonoBehaviour
{
    public int score = 0;
    public TextMeshProUGUI scoreText;


    public void AddScore(int amount)
    {
        score += amount;
        scoreText.text = "Score: " + score;
    }
}