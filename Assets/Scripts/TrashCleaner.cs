using UnityEngine;

public class TrashCleaner : MonoBehaviour
{
    public GameFinishUI panel;

    public float range = 5f;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(
                new Vector3(Screen.width / 2, Screen.height / 2)
            );

            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, range))
            {
                if (hit.collider.CompareTag("Trash"))
                {
                    panel.AddScore();
                    GetComponent<AudioSource>().Play();
                    Destroy(hit.collider.transform.root.gameObject);
                }
            }
        }
    }
}