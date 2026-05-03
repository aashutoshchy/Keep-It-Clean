using UnityEngine;
using DoorScript;

public class DoorRaycast : MonoBehaviour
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

                Door door = hit.collider.GetComponentInParent<Door>();

                if (door != null)
                {
                    Debug.Log("Door detected!");
                    door.OpenDoor();
                }
            }
        }
    }
}