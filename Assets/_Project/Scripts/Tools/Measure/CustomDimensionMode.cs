using UnityEngine;
using Viewer.Navigation;
using Viewer.Tools.Snapping;

namespace Viewer.Tools.Measure
{
    /// <summary>
    /// The Custom dimension mode of the Measure tool: the user places two points on the model,
    /// each by press, drag and release, and gets the distance between them.
    /// 1. It owns presses that land on the model (so the model doesn't move while a point is dragged),
    /// 2. lets presses on empty space go to navigation (so the model can be turned between the two points),
    /// 3. keeps track of which step of a measurement it is in,
    /// 4. tells the visual what each point snapped to (surface, edge, corner) and when a drag ends, and
    /// 5. cancels an unfinished measurement on Exit (closing the tool or switching mode); finished ones stay.
    /// Points are stored in ModelRoot's local space, so they stay attached when the model rotates.
    /// </summary>
    public class CustomDimensionMode : IMeasureMode
    {
        // The steps of one measurement, ordered.
        private enum Step
        {
            WaitingForFirstPoint,
            DraggingFirstPoint,
            WaitingForSecondPoint,
            DraggingSecondPoint
        }

        private readonly CameraRig _camera;
        private readonly ModelRoot _model;
        private readonly float _unitsToMillimetres;
        private readonly MeasurementVisual _visualPrefab;
        private readonly SnapService _snap;

        private Step _step = Step.WaitingForFirstPoint;
        private Vector3 _firstPointLocal;    // in ModelRoot's local space
        private Vector3 _secondPointLocal;   // in ModelRoot's local space
        private MeasurementVisual _currentVisual;  // the measurement in progress; null when none

        public CustomDimensionMode(CameraRig camera, ModelRoot model, float unitsToMillimetres, MeasurementVisual visualPrefab, SnapService snap)
        {
            _camera = camera;
            _model = model;
            _unitsToMillimetres = unitsToMillimetres;
            _visualPrefab = visualPrefab;
            _snap = snap;
        }

        public void Enter()
        {
            _step = Step.WaitingForFirstPoint;
            Debug.Log("[Custom] Enter: press on the model to place the first point.");
        }

        // Closing the tool or switching mode: cancel an unfinished measurement, keep finished ones.
        public void Exit()
        {
            // Destroy the unfinished visual if there is one, and go back to waiting for a first point.
            if (_currentVisual != null)
            {
                Object.Destroy(_currentVisual.gameObject);
                _currentVisual = null;
                Debug.Log("[Custom] Exit: unfinished measurement cancelled.");
            }
            else
            {
                Debug.Log("[Custom] Exit: nothing unfinished.");
            }

            _step = Step.WaitingForFirstPoint;
        }

        /// <summary>
        /// True = the press landed on the model: Custom owns the gesture and the model does not move.
        /// False = empty space: navigation gets the gesture, so the user can pan or rotate between points.
        /// </summary>
        public bool OnPointerDown(Vector2 screenPosition)
        {
            // No point found on the model: let navigation handle the drag.
            Vector3 pointLocal;
            SnapKind kind;
            if (!TryFindPoint(screenPosition, out pointLocal, out kind))
            {
                Debug.Log("[Custom] Press on empty space: navigation gets it.");
                return false;
            }

            // A point was found on the model: Custom owns the drag, and the model does not move.
            // Check which step we are in, and store the point in the right place.
            if (_step == Step.WaitingForFirstPoint)
            {
                _firstPointLocal = pointLocal;
                _currentVisual = CreateVisual();
                _currentVisual.ShowFirstPoint(_firstPointLocal, kind);
                _step = Step.DraggingFirstPoint;
                Debug.Log("[Custom] First point started on " + kind + ".");
                return true;
            }

            if (_step == Step.WaitingForSecondPoint)
            {
                _secondPointLocal = pointLocal;
                _currentVisual.ShowBothPoints(_firstPointLocal, _secondPointLocal, DistanceInMillimetres(), kind);
                _step = Step.DraggingSecondPoint;
                Debug.Log("[Custom] Second point started on " + kind + ".");
                return true;
            }

            // Already dragging: a second press can't start while one is held, so ignore it.
            return false;
        }

        // While dragging, the point follows the cursor. Off the model, it keeps its last position and colour.
        public void OnPointerDrag(Vector2 screenPosition)
        {
            Vector3 pointLocal;
            SnapKind kind;
            if (!TryFindPoint(screenPosition, out pointLocal, out kind))
            {
                return;
            }

            if (_step == Step.DraggingFirstPoint)
            {
                _firstPointLocal = pointLocal;
                _currentVisual.ShowFirstPoint(_firstPointLocal, kind);
            }
            else if (_step == Step.DraggingSecondPoint)
            {
                _secondPointLocal = pointLocal;
                _currentVisual.ShowBothPoints(_firstPointLocal, _secondPointLocal, DistanceInMillimetres(), kind);
            }
            // Not logged: it runs every frame the mouse moves.
        }

        public void OnPointerUp(Vector2 screenPosition)
        {
            if (_step == Step.DraggingFirstPoint)
            {
                // The dot stops being dragged, so it goes back to the normal colour.
                _currentVisual.PointReleased();
                _step = Step.WaitingForSecondPoint;
                Debug.Log("[Custom] First point placed. You can rotate the model, then place the second point.");
                return;
            }

            if (_step == Step.DraggingSecondPoint)
            {
                // Tell the visual before letting go of it: after the next line we no longer hold it.
                _currentVisual.PointReleased();

                // The visual stays under ModelRoot; it is no longer "in progress", so Exit won't delete it.
                _currentVisual = null;

                _step = Step.WaitingForFirstPoint;

                Debug.Log("[Custom] Measurement finished: " + DistanceInMillimetres().ToString("0") + " mm.");
            }
        }

        public void OnPointerMove(Vector2 screenPosition)
        {
            // Nothing: the hover marker was left out. It would go here if added later.
        }

        /// <summary>
        /// Where would a point land under this screen position, and what did it snap to?
        /// SnapService tries corner, then edge, then surface.
        /// </summary>
        private bool TryFindPoint(Vector2 screenPosition, out Vector3 pointLocal, out SnapKind kind)
        {
            SnapResult snap;
            if (!_snap.TrySnap(screenPosition, out snap))
            {
                pointLocal = Vector3.zero;
                kind = SnapKind.Surface;
                return false;
            }

            kind = snap.Kind;

            // Store it relative to the model, so it stays attached when the model rotates.
            pointLocal = _model.transform.InverseTransformPoint(snap.Point);
            return true;
        }

        private MeasurementVisual CreateVisual()
        {
            MeasurementVisual visual = Object.Instantiate(_visualPrefab, _model.transform);
            visual.Initialise(_camera);
            visual.transform.localPosition = Vector3.zero;
            visual.transform.localRotation = Quaternion.identity;
            visual.transform.localScale = Vector3.one;
            visual.name = "Measurement";
            return visual;
        }

        private float DistanceInMillimetres()
        {
            Vector3 firstWorld = _model.transform.TransformPoint(_firstPointLocal);
            Vector3 secondWorld = _model.transform.TransformPoint(_secondPointLocal);
            return Vector3.Distance(firstWorld, secondWorld) * _unitsToMillimetres;
        }
    }
}