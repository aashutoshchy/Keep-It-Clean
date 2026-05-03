using UnityEngine;

public class FanRotate : MonoBehaviour
{
    [SerializeField] private float speed = 300f;

    void Update()
    {
        // Debug.Log("Running");
        transform.Rotate(0f, speed * Time.deltaTime, 0f);
    }
}