using UnityEngine;

public class BillboardToCamera : MonoBehaviour
{
    private Camera cam;

    private void Start()
    {
        cam = Camera.main;
    }

    private void LateUpdate()
    {
        if (cam == null) return;

        Vector3 dir = transform.position - cam.transform.position;
        dir.y = 0f; // keep upright
        transform.rotation = Quaternion.LookRotation(dir);
    }
}
