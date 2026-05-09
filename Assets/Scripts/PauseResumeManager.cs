using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.SceneManagement;

public class UIManager : MonoBehaviour
{
    public GameObject pauseUI;

    public void OnRestart()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }

    public void OnResume()
    {
        pauseUI.SetActive(false);
    }

    public void OnExit()
    {
        Application.Quit();
    }

    public void OnPause() {
        pauseUI.SetActive(true);
    }
}
