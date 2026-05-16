using UnityEngine;
using DoorScript;

public class Raycast : MonoBehaviour
{
    public float distance = 7f;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = new Ray(transform.position, transform.forward);
            RaycastHit hit;

            if (Physics.Raycast(ray, out hit, distance))
            {
                Debug.Log("Hit: " + hit.collider.name);

                // Door
                Door door = hit.collider.GetComponentInParent<Door>();

                if (door != null)
                {
                    door.OpenDoor();
                }

                // Notice Board
                NoticeManager notice = hit.collider.GetComponent<NoticeManager>();

                if (notice != null)
                {
                    notice.ToggleNotice();
                }

                // Bell
                Bell bell = hit.collider.GetComponent<Bell>();

                if (bell != null)
                {
                    bell.RingBell();
                }
            }
        }
    }
}