using UnityEngine;

public class CameraFollow : MonoBehaviour
{
    [SerializeField] private Transform target;
    [SerializeField] private float smoothTime = 0.2f;
    [SerializeField] private GameObject mapObject;
    [SerializeField] private Camera cam;

    private BoxCollider2D _mapBoundsCollider;
    private Vector3 _velocity = Vector3.zero;

    private float _minX;
    private float _maxX;
    private float _fixedY;

    private void Start()
    {
        if (cam == null)
            cam = Camera.main;

        if (target == null)
        {
            Debug.LogError("CameraFollow: Chưa gán Target (Player)!");
            enabled = false;
            return;
        }

        if (mapObject == null)
        {
            Debug.LogError("CameraFollow: Chưa gán Map Object!");
            enabled = false;
            return;
        }

        _mapBoundsCollider = mapObject.GetComponent<BoxCollider2D>();

        if (_mapBoundsCollider == null)
        {
            Debug.LogError("CameraFollow: Map Object chưa có BoxCollider2D!");
            enabled = false;
            return;
        }

        _fixedY = transform.position.y;

        CalculateBounds();
    }

    private void CalculateBounds()
    {
        Bounds bounds = _mapBoundsCollider.bounds;

        float camHalfHeight = cam.orthographicSize;
        float camHalfWidth = camHalfHeight * cam.aspect;

        _minX = bounds.min.x + camHalfWidth;
        _maxX = bounds.max.x - camHalfWidth;
    }

    private void LateUpdate()
    {
        if (target == null)
            return;

        Vector3 desiredPosition = new Vector3(
            target.position.x,
            _fixedY,
            transform.position.z
        );

        Vector3 smoothedPosition = Vector3.SmoothDamp(
            transform.position,
            desiredPosition,
            ref _velocity,
            smoothTime
        );

        smoothedPosition.x = Mathf.Clamp(
            smoothedPosition.x,
            _minX,
            _maxX
        );

        smoothedPosition.y = _fixedY;

        transform.position = smoothedPosition;
    }
}