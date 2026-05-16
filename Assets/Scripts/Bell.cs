using UnityEngine;

public class Bell : MonoBehaviour
{
    public AudioClip bellSound;
    private AudioSource audioSource;

    void Start()
    {
        audioSource = GetComponent<AudioSource>();
    }

    public void RingBell()
    {
        audioSource.PlayOneShot(bellSound);
    }
}