using UnityEngine;

public class CameraHolder : MonoBehaviour
{
    public Transform followObject;
    public float smoothTime;
    private Vector3 _vel;

    private void FixedUpdate()
    {
        var followPos = followObject.position;
        followPos.y = 0;
        transform.position = Vector3.SmoothDamp(transform.position,
            followPos, ref _vel, smoothTime);
    }
}
