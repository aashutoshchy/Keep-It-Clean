using UnityEngine;
using TMPro;

public class NextLevelUI : MonoBehaviour
{
    public GameObject nextLevelUI;

    public TMP_Text scoreText;

    int score = 0;

    void Start()
    {
        nextLevelUI.SetActive(false);

        scoreText.text = "Score: 0";
    }

    public void AddScore()
    {
        score++;

        scoreText.text = "Score: " + score;

        if (score >= 2)
        {
            nextLevelUI.SetActive(true);

            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            Time.timeScale = 0f;
        }
    }
}