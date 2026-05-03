using UnityEngine;

public class TrashCleaner : MonoBehaviour
{
    public ScoreManager scoreManager;
    public float range = 5f;

    void Start()
    {
        scoreManager = FindFirstObjectByType<ScoreManager>();
    }

    void Update()
    {
        if (Input.GetMouseButtonDown(0)) // Left click
        {
            Ray ray = Camera.main.ScreenPointToRay(
                new Vector3(Screen.width / 2, Screen.height / 2)
            );

            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, range))
            {
                if (hit.collider.GetComponentInParent<Transform>().CompareTag("Trash"))
                {
                    scoreManager.AddScore(1);
                    Destroy(hit.collider.transform.root.gameObject);
                }
            }
        }
    }
}