using UnityEngine;
using TMPro;

public class GameFinishUI : MonoBehaviour
{
    public GameObject gameFinishUI;

    public TMP_Text scoreText;

    int score = 0;

    void Start()
    {
        gameFinishUI.SetActive(false);

        scoreText.text = "Score: 0";
    }

    public void AddScore()
    {
        score++;

        scoreText.text = "Score: " + score;

        if (score >= 8)
        {
            GetComponent<AudioSource>().Play();
            gameFinishUI.SetActive(true);
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;

            Time.timeScale = 0f;
        }
    }
}