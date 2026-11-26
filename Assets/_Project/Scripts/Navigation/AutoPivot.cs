using UnityEngine;

/// <summary>
/// Lives on [Viewer]. Chooses the point the model rotates around.
/// It does not touch UI: the marker on screen is PivotMarkerUI's job.
///
/// Rules (from the brief):
///  - At the start, the pivot is the centre of the model.
///  - The pivot is always near the centre of the view: we pick it on the ray through the
///    exact centre of the screen.
///  - The model must not move when the pivot changes: choosing a pivot only stores a value,
///    it never moves the model or the camera.
///
/// The pivot is stored in ModelRoot's LOCAL space ("this point on the model"), so it moves
/// with the model when the model rotates.
/// </summary>
public class AutoPivot : MonoBehaviour
{
    [SerializeField] private Camera viewCamera;
    [SerializeField] private ModelController modelController;

    [Tooltip("Layer(s) the model parts are on. Set this to 'Model'.")]
    [SerializeField] private LayerMask modelLayers;

    private Vector3 pivotLocal; // in ModelRoot's local space

    /// <summary>The pivot in world space (where it is right now).</summary>
    public Vector3 PivotWorld => modelController.transform.TransformPoint(pivotLocal);

    private void Awake()
    {
        if (viewCamera == null) Debug.LogError("[Pivot] View Camera is not assigned.");
        if (modelController == null) Debug.LogError("[Pivot] Model Controller is not assigned.");
        if (modelLayers.value == 0) Debug.LogWarning("[Pivot] Model Layers is set to Nothing. Set it to 'Model'.");
    }

    /// <summary>
    /// Back to the centre of the model. ModelController centres the model on ModelRoot,
    /// so the model's centre is ModelRoot's own origin: local (0, 0, 0).
    /// </summary>
    public void ResetToCentre()
    {
        pivotLocal = Vector3.zero;
        Debug.Log($"[Pivot] Reset to model centre {PivotWorld}");
    }

    /// <summary>
    /// Pick a new pivot on the ray through the centre of the screen.
    /// Called when a rotate drag starts. Returns the pivot in world space.
    /// </summary>
    public Vector3 ChoosePivot()
    {
        Ray centreRay = viewCamera.ViewportPointToRay(new Vector3(0.5f, 0.5f, 0f));
        Vector3 newPivot;

        if (Physics.Raycast(centreRay, out RaycastHit hit, Mathf.Infinity, modelLayers))
        {
            // Looking at the model: rotate around the part we are looking at.
            newPivot = hit.point;
            Debug.Log($"[Pivot] Centre ray hit the model at {newPivot}");
        }
        else
        {
            // Looking at empty space or through a gap: stay on the centre ray,
            // at the same depth as the previous pivot.
            float depth = Vector3.Dot(PivotWorld - centreRay.origin, centreRay.direction);
            if (depth <= 0f)
            {
                // Previous pivot is behind the camera (should not happen): use the model centre's depth.
                depth = Vector3.Dot(modelController.transform.position - centreRay.origin, centreRay.direction);
            }

            newPivot = centreRay.GetPoint(Mathf.Max(depth, 0.01f));
            Debug.Log($"[Pivot] Centre ray missed the model, using depth {depth:F2} → {newPivot}");
        }

        pivotLocal = modelController.transform.InverseTransformPoint(newPivot);
        return newPivot;
    }
}