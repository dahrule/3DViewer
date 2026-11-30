using TMPro;
using UnityEngine;
using Viewer.Navigation;
using Viewer.Tools.Snapping;

namespace Viewer.Tools.Measure
{
    /// <summary>
    /// What one measurement looks like, on a prefab created as a child of ModelRoot.
    /// 1. It shows a dot at the first point while that point is placed,
    /// 2. then a line, a dot at each end and a distance label once the second point is being placed,
    /// 3. turns the label to face the camera,
    /// 4. keeps the line, dots and label the same size on screen at any zoom (every frame, in LateUpdate), and
    /// 5. colours the dot being dragged by what it snapped to (surface, edge, corner).
    /// The label is a small world-space canvas: its layout (panel, icon, text) is done by Unity's layout
    /// components, and one canvas unit is scaled to one screen pixel, so its sizes are set in pixels.
    /// Everything is drawn on top of the model; the label is drawn on top of the line (Sorting Order).
    /// It only draws: it never decides when it is shown, moved or removed (CustomDimensionMode does).
    /// </summary>
    public class MeasurementVisual : MonoBehaviour
    {
        // Drawing order between the on-top parts: higher numbers are drawn later, so they appear in front.
        private const int LineOrder = 0;
        private const int DotOrder = 1;
        private const int LabelOrder = 2;

        // The colour property of the AlwaysOnTop shader the dots use.
        private static readonly int ColorProperty = Shader.PropertyToID("_Color");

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

        [Header("Dot colours, by what the point snapped to")]
        [Tooltip("The normal colour, also used when the point is on a plain surface.")]
        [SerializeField] private Color surfaceColour = new Color32(0x7A, 0x10, 0x33, 0xFF);
        [Tooltip("Same yellow as the debug edge lines.")]
        [SerializeField] private Color edgeColour = Color.yellow;
        [Tooltip("Same green as the debug snapped-corner cross.")]
        [SerializeField] private Color cornerColour = Color.green;
        [Tooltip("Off: only the dot being dragged shows its snap colour. On: finished points keep it.")]
        [SerializeField] private bool keepSnapColours;

        private CameraRig _camera;
        private Vector3 _firstLocal;
        private Vector3 _secondLocal;
        private bool _hasSecondPoint;

        // Which dot is being dragged: 0 = none, 1 = first, 2 = second.
        private int _draggedDot;
        private SnapKind _firstKind;
        private SnapKind _secondKind;
        private Renderer _firstDotRenderer;
        private Renderer _secondDotRenderer;
        private MaterialPropertyBlock _colourBlock;

        private void Awake()
        {
            // The positions we give are in ModelRoot's local space, so the line must use local space too.
            line.useWorldSpace = false;
            line.positionCount = 2;

            // Looked up once here, not every time a colour changes.
            _firstDotRenderer = firstDot.GetComponent<Renderer>();
            _secondDotRenderer = secondDot.GetComponent<Renderer>();
            _colourBlock = new MaterialPropertyBlock();

            // Everything is on top of the model; among themselves, the label covers the line and dots.
            line.sortingOrder = LineOrder;
            _firstDotRenderer.sortingOrder = DotOrder;
            _secondDotRenderer.sortingOrder = DotOrder;
            labelCanvas.sortingOrder = LabelOrder;

            labelCanvas.gameObject.SetActive(false);
        }

        /// <summary>Called once by CustomDimensionMode right after creating this copy: the camera to face and size against.</summary>
        public void Initialise(CameraRig camera)
        {
            _camera = camera;
        }

        /// <summary>Only the first point exists yet: one dot, no line, no label. The first dot is being dragged.</summary>
        public void ShowFirstPoint(Vector3 firstLocal, SnapKind kind)
        {
            _firstLocal = firstLocal;
            _hasSecondPoint = false;
            _firstKind = kind;
            _draggedDot = 1;

            firstDot.localPosition = firstLocal;
            firstDot.gameObject.SetActive(true);
            secondDot.gameObject.SetActive(false);
            line.enabled = false;
            labelCanvas.gameObject.SetActive(false);

            ApplyDotColours();
        }

        /// <summary>
        /// Both points: two dots, the line between them, and the distance label. The second dot is being dragged.
        /// Only the second point's kind is passed: the first point's kind was stored when it was placed.
        /// </summary>
        public void ShowBothPoints(Vector3 firstLocal, Vector3 secondLocal, float distanceMillimetres, SnapKind secondKind)
        {
            _firstLocal = firstLocal;
            _secondLocal = secondLocal;
            _hasSecondPoint = true;
            _secondKind = secondKind;
            _draggedDot = 2;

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

            ApplyDotColours();
        }

        /// <summary>The user let go: no dot is dragged any more, so it goes back to the normal colour.</summary>
        public void PointReleased()
        {
            _draggedDot = 0;
            ApplyDotColours();
        }

        // A dot shows its snap colour while it's dragged, or always if Keep Snap Colours is on.
        private void ApplyDotColours()
        {
            Color firstColour = surfaceColour;
            if (_draggedDot == 1 || keepSnapColours)
            {
                firstColour = ColourFor(_firstKind);
            }

            Color secondColour = surfaceColour;
            if (_draggedDot == 2 || keepSnapColours)
            {
                secondColour = ColourFor(_secondKind);
            }

            SetDotColour(_firstDotRenderer, firstColour);
            SetDotColour(_secondDotRenderer, secondColour);
        }

        private Color ColourFor(SnapKind kind)
        {
            if (kind == SnapKind.Corner)
            {
                return cornerColour;
            }

            if (kind == SnapKind.Edge)
            {
                return edgeColour;
            }

            return surfaceColour;
        }

        // Overrides the colour on this one renderer only; the shared material asset is not changed.
        private void SetDotColour(Renderer dot, Color colour)
        {
            dot.GetPropertyBlock(_colourBlock);
            _colourBlock.SetColor(ColorProperty, colour);
            dot.SetPropertyBlock(_colourBlock);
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
