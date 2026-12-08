using DG.Tweening;
using UnityEngine;

public class CameraHolder : MonoBehaviour
{
    public Transform followObject;
    public float smoothTime;
    private Vector3 _vel;

    public Vector3 normalPos;
    public Vector3 zoominPos;

    private void FixedUpdate()
    {
        var followPos = followObject.position;
        followPos.y = 0;
        transform.position = Vector3.SmoothDamp(transform.position,
            followPos, ref _vel, smoothTime);
    }

    public void ZoomCamera()
    {
        GetComponentInChildren<Camera>().transform.DOLocalMove(zoominPos, 3f);
    }

    public void ResetCameraPosition()
    {
        GetComponentInChildren<Camera>().transform.DOKill();
        GetComponentInChildren<Camera>().transform.localPosition = normalPos;
    }
}
