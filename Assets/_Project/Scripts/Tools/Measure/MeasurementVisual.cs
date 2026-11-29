using UnityEngine;

namespace Viewer.Tools.Measure
{
    /// <summary>
    /// What one measurement looks like, on a prefab created as a child of ModelRoot.
    /// 1. It shows a dot at the first point while that point is placed,
    /// 2. then a line and a dot at each end once the second point is being placed.
    /// Points are given in ModelRoot's local space; because this object is a child of ModelRoot,
    /// the measurement turns with the model without any extra code.
    /// It only draws: it never decides when it is shown, moved or removed (CustomDimensionMode does).
    /// </summary>
    public sealed class MeasurementVisual : MonoBehaviour
    {
        [Tooltip("Uses local space: positions are relative to this object, which sits at ModelRoot's origin.")]
        [SerializeField] private LineRenderer line;
        [SerializeField] private Transform firstDot;
        [SerializeField] private Transform secondDot;

        private void Awake()
        {
            // The positions we give are in ModelRoot's local space, so the line must use local space too.
            line.useWorldSpace = false;
            line.positionCount = 2;
        }

        /// <summary>Only the first point exists yet: one dot, no line.</summary>
        public void ShowFirstPoint(Vector3 firstLocal)
        {
            firstDot.localPosition = firstLocal;
            firstDot.gameObject.SetActive(true);
            secondDot.gameObject.SetActive(false);
            line.enabled = false;
        }

        /// <summary>Both points: two dots and the line between them.</summary>
        public void ShowBothPoints(Vector3 firstLocal, Vector3 secondLocal)
        {
            firstDot.localPosition = firstLocal;
            secondDot.localPosition = secondLocal;
            firstDot.gameObject.SetActive(true);
            secondDot.gameObject.SetActive(true);

            line.SetPosition(0, firstLocal);
            line.SetPosition(1, secondLocal);
            line.enabled = true;
        }
    }
}