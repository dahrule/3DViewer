using UnityEngine;

/// <summary>
/// Lives on Main Camera. The camera only moves (frame, pan, zoom).
/// It never rotates: it always looks straight down, so screen-right = world +X
/// and screen-up = world +Z.
/// </summary>
[RequireComponent(typeof(Camera))]
public class CameraController : MonoBehaviour
{
    [Header("View")]
    [SerializeField, Range(10f, 90f)] private float fieldOfView = 30f;

    [Tooltip("1 = model touches the screen edges. 1.15 = 15% empty space around it.")]
    [SerializeField, Min(1f)] private float frameMargin = 1.15f;

    [Header("Mouse")]
    [Tooltip("Layer(s) the model parts are on. Set this to 'Model'.")]
    [SerializeField] private LayerMask modelLayers;

    [Header("Zoom")]
    [Tooltip("How much closer one scroll step moves the camera (0.1 = 10%).")]
    [SerializeField, Range(0.01f, 0.5f)] private float zoomStep = 0.1f;

    [Tooltip("Closest distance to the point under the cursor, as a fraction of the model size.")]
    [SerializeField, Min(0.001f)] private float minDistanceFactor = 0.02f;

    [Tooltip("Farthest distance, as a multiple of the framed distance.")]
    [SerializeField, Min(1f)] private float maxDistanceFactor = 3f;

    private static readonly Quaternion TopDownRotation = Quaternion.Euler(90f, 0f, 0f);

    private Camera cam;

    // Set by Frame(), from the model's size.
    private float minDistance = 0.1f;
    private float maxDistance = 100f;
    private float modelCentreHeight;

    // Set when a pan starts.
    private Vector3 grabPoint;
    private Plane panPlane;

    private void Awake()
    {
        cam = GetComponent<Camera>();
        cam.orthographic = false;
        cam.fieldOfView = fieldOfView;
        transform.rotation = TopDownRotation;

        if (modelLayers.value == 0)
        {
            Debug.LogWarning("[Camera] Model Layers is set to Nothing. Set it to 'Model' in the Inspector.");
        }
    }

    // ---------- Frame ----------

    /// <summary>
    /// Places the camera above the bounds so the whole model fits on screen,
    /// and works out the zoom limits from the model's size.
    /// </summary>
    public void Frame(Bounds bounds)
    {
        // Half of the vertical and horizontal viewing angles, in radians.
        float halfVertical = fieldOfView * 0.5f * Mathf.Deg2Rad;
        float halfHorizontal = Mathf.Atan(Mathf.Tan(halfVertical) * cam.aspect);

        // Looking down: the model's Z size must fit the screen height,
        // and its X size must fit the screen width. Take whichever needs more distance.
        float distanceForDepth = bounds.extents.z * frameMargin / Mathf.Tan(halfVertical);
        float distanceForWidth = bounds.extents.x * frameMargin / Mathf.Tan(halfHorizontal);
        float distance = Mathf.Max(distanceForDepth, distanceForWidth);

        // Measure the distance from the top of the model, so nothing sticks out.
        transform.position = new Vector3(bounds.center.x, bounds.max.y + distance, bounds.center.z);
        transform.rotation = TopDownRotation;

        // Size-based limits, so they suit any model.
        modelCentreHeight = bounds.center.y;
        minDistance = bounds.size.magnitude * minDistanceFactor;
        maxDistance = (distance + bounds.extents.y) * maxDistanceFactor;

        Debug.Log($"[Camera] Framed model. Position = {transform.position}, zoom limits = {minDistance:F2}..{maxDistance:F2} m");
    }

    // ---------- Pan ----------

    /// <summary>Remember the 3D point under the cursor. Pan keeps it under the cursor.</summary>
    public void BeginPan(Vector2 screenPosition)
    {
        grabPoint = GetPointUnderCursor(screenPosition);
        panPlane = new Plane(Vector3.up, grabPoint);
    }

    /// <summary>Slide the camera sideways so the grabbed point stays under the cursor.</summary>
    public void Pan(Vector2 screenPosition)
    {
        Ray ray = cam.ScreenPointToRay(screenPosition);
        if (!panPlane.Raycast(ray, out float hitDistance))
        {
            return;
        }

        Vector3 pointNowUnderCursor = ray.GetPoint(hitDistance);
        Vector3 move = grabPoint - pointNowUnderCursor;

        // Only sideways: the camera never changes height while panning.
        transform.position += new Vector3(move.x, 0f, move.z);
    }

    // ---------- Zoom ----------

    /// <summary>
    /// Move toward (scroll up) or away from (scroll down) the point under the cursor.
    /// Only the scroll direction is used, so every mouse behaves the same.
    /// </summary>
    public void Zoom(Vector2 screenPosition, float scrollAmount)
    {
        if (Mathf.Approximately(scrollAmount, 0f))
        {
            return;
        }

        Vector3 target = GetPointUnderCursor(screenPosition);
        Vector3 offset = transform.position - target;

        bool zoomIn = scrollAmount > 0f;
        float factor = zoomIn ? 1f - zoomStep : 1f / (1f - zoomStep);

        float newDistance = Mathf.Clamp(offset.magnitude * factor, minDistance, maxDistance);
        transform.position = target + offset.normalized * newDistance;
    }

    // ---------- Helpers ----------

    /// <summary>
    /// The 3D point under the cursor: on the model if the cursor is over it,
    /// otherwise on a flat plane through the model's centre.
    /// </summary>
    public Vector3 GetPointUnderCursor(Vector2 screenPosition)
    {
        Ray ray = cam.ScreenPointToRay(screenPosition);

        if (Physics.Raycast(ray, out RaycastHit hit, Mathf.Infinity, modelLayers))
        {
            return hit.point;
        }

        Plane modelPlane = new Plane(Vector3.up, new Vector3(0f, modelCentreHeight, 0f));
        if (modelPlane.Raycast(ray, out float hitDistance))
        {
            return ray.GetPoint(hitDistance);
        }

        // Ray points away from the plane (should not happen when looking down).
        return transform.position + transform.forward * 10f;
    }
}