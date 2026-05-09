using UnityEngine;
using UnityEngine.UI;

public class MusicToggle : MonoBehaviour
{
    [SerializeField] private AudioSource backgroundMusic;
    [SerializeField] private Toggle musicToggle;

    private void Start()
    {
        musicToggle.onValueChanged.AddListener(ToggleMusic);
    }

    private void ToggleMusic(bool isOn)
    {
        if (!isOn)
        {
            backgroundMusic.Play();
        }
        else
        {
            backgroundMusic.Pause();
        }
    }
}