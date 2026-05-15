using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class NextLevel : MonoBehaviour
{

    public GameObject nextLevelUI;

   public void onNext()
    {

            Time.timeScale = 1f;
            Cursor.lockState = CursorLockMode.Locked;
            Cursor.visible = false;

            SceneManager.LoadScene(SceneManager.GetActiveScene().buildIndex + 1);
    }

   public void onExit()
    {
        Application.Quit();
    }
}