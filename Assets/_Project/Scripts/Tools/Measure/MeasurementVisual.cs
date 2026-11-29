using TMPro;
using UnityEngine;
using Viewer.Navigation;

namespace Viewer.Tools.Measure
{
    /// <summary>
    /// What one measurement looks like, on a prefab created as a child of ModelRoot.
    /// 1. It shows a dot at the first point while that point is placed,
    /// 2. then a line, a dot at each end and a distance label once the second point is being placed,
    /// 3. turns the label to face the camera, and
    /// 4. keeps the line, dots and label the same size on screen at any zoom (every frame, in LateUpdate).
    /// The label is a small world-space canvas: its layout (panel, icon, text) is done by Unity's layout
    /// components, and one canvas unit is scaled to one screen pixel, so its sizes are set in pixels.
    /// Everything is drawn on top of the model; the label is drawn on top of the line (Sorting Order).
    /// It only draws: it never decides when it is shown, moved or removed (CustomDimensionMode does).
    /// </summary>
    public sealed class MeasurementVisual : MonoBehaviour
    {
        // Drawing order between the on-top parts: higher numbers are drawn later, so they appear in front.
        private const int LineOrder = 0;
        private const int DotOrder = 1;
        private const int LabelOrder = 2;

        [Tooltip("Uses local space: positions are relative to this object, which sits at ModelRoot's origin.")]
        [SerializeField] private LineRenderer line;
        [SerializeField] private Transform firstDot;
        [SerializeField] private Transform secondDot;

        [Header("Label (a small world-space canvas)")]
        [Tooltip("Moved, turned and scaled as a whole. One canvas unit = one screen pixel.")]
        [SerializeField] private Canvas labelCanvas;
        [SerializeField] private TMP_Text label;

        [Header("Size on screen, in pixels")]
        [SerializeField] private float lineWidthPixels = 3f;
        [SerializeField] private float dotSizePixels = 10f;

        private CameraRig _camera;
        private Vector3 _firstLocal;
        private Vector3 _secondLocal;
        private bool _hasSecondPoint;

        private void Awake()
        {
            // The positions we give are in ModelRoot's local space, so the line must use local space too.
            line.useWorldSpace = false;
            line.positionCount = 2;

            // Everything is on top of the model; among themselves, the label covers the line and dots.
            line.sortingOrder = LineOrder;
            firstDot.GetComponent<Renderer>().sortingOrder = DotOrder;
            secondDot.GetComponent<Renderer>().sortingOrder = DotOrder;
            labelCanvas.sortingOrder = LabelOrder;

            labelCanvas.gameObject.SetActive(false);
        }

        /// <summary>Called once by CustomDimensionMode right after creating this copy: the camera to face and size against.</summary>
        public void Initialise(CameraRig camera)
        {
            _camera = camera;
        }

        /// <summary>Only the first point exists yet: one dot, no line, no label.</summary>
        public void ShowFirstPoint(Vector3 firstLocal)
        {
            _firstLocal = firstLocal;
            _hasSecondPoint = false;

            firstDot.localPosition = firstLocal;
            firstDot.gameObject.SetActive(true);
            secondDot.gameObject.SetActive(false);
            line.enabled = false;
            labelCanvas.gameObject.SetActive(false);
        }

        /// <summary>Both points: two dots, the line between them, and the distance label.</summary>
        public void ShowBothPoints(Vector3 firstLocal, Vector3 secondLocal, float distanceMillimetres)
        {
            _firstLocal = firstLocal;
            _secondLocal = secondLocal;
            _hasSecondPoint = true;

            firstDot.localPosition = firstLocal;
            secondDot.localPosition = secondLocal;
            firstDot.gameObject.SetActive(true);
            secondDot.gameObject.SetActive(true);

            line.SetPosition(0, firstLocal);
            line.SetPosition(1, secondLocal);
            line.enabled = true;

            // The panel's layout components resize it to fit the new text automatically.
            label.text = FormatDistance(distanceMillimetres);
            labelCanvas.gameObject.SetActive(true);
        }

        // Runs after every Update, so the camera and the model have already moved this frame.
        private void LateUpdate()
        {
            if (_camera == null)
            {
                return;
            }

            KeepSizeOnScreen(firstDot, dotSizePixels);
            KeepSizeOnScreen(secondDot, dotSizePixels);

            if (!_hasSecondPoint)
            {
                return;
            }

            Vector3 firstWorld = transform.TransformPoint(_firstLocal);
            Vector3 secondWorld = transform.TransformPoint(_secondLocal);

            // A line can have a different width at each end: each end gets its own pixel size.
            line.startWidth = lineWidthPixels * WorldUnitsPerPixelAt(firstWorld);
            line.endWidth = lineWidthPixels * WorldUnitsPerPixelAt(secondWorld);

            // The label sits at the middle of the line and faces the camera.
            // Scaled so one canvas unit covers one screen pixel: its pixel sizes stay true at any zoom.
            Vector3 middle = (firstWorld + secondWorld) * 0.5f;
            Transform labelTransform = labelCanvas.transform;
            labelTransform.position = middle;
            labelTransform.rotation = _camera.transform.rotation;
            labelTransform.localScale = Vector3.one * WorldUnitsPerPixelAt(middle);
        }

        private void KeepSizeOnScreen(Transform element, float pixels)
        {
            if (!element.gameObject.activeSelf)
            {
                return;
            }

            element.localScale = Vector3.one * (pixels * WorldUnitsPerPixelAt(element.position));
        }

        // How much of the world one screen pixel covers at this point. Uses the camera's own maths.
        private float WorldUnitsPerPixelAt(Vector3 worldPoint)
        {
            float depth = _camera.DepthOf(worldPoint);
            if (depth < 0.001f)
            {
                depth = 0.001f;   // behind or right at the camera: avoid zero or negative sizes
            }

            return _camera.WorldUnitsPerPixelAt(depth);
        }

        private static string FormatDistance(float millimetres)
        {
            return Mathf.RoundToInt(millimetres) + " mm";
        }
    }
}