using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Viewer.Core;
using Viewer.InputRouting;
using Viewer.Navigation;
using Viewer.UI.Presenters;
using Viewer.UI.Views;

namespace Viewer.Bootstrap
{
    /// <summary>
    /// Composition root: the only class that knows every layer and the only place that creates things.
    /// Each object gets exactly what it uses through its constructor (or Init for MonoBehaviours).
    /// No singletons, no service locator, no FindObjectOfType.
    /// </summary>
    public sealed class ViewerBootstrap : MonoBehaviour
    {
        [Header("Scene")]
        [SerializeField] private CameraRig cameraRig;
        [SerializeField] private ModelRoot modelRoot;
        [SerializeField] private PivotMarker pivotMarker;

        [Header("Input")]
        [SerializeField] private InputActionAsset inputActions;

        [Header("UI")]
        [SerializeField] private HeaderView headerView;
        [SerializeField] private NavModeTabsView navModeTabsView;

        [Header("Tuning")]
        [SerializeField] private NavigationSettings navigationSettings = new NavigationSettings();

        private InputRouter _input;

        // Start, not Awake: every scene object has run its own Awake by now.
        private void Start()
        {
            // Order matters only where one object reads another's state at creation:
            // the camera frames the model's bounds, and the pivot starts at their centre.
            var reset = new ViewerReset();
            modelRoot.Init(reset);
            cameraRig.Init(reset, modelRoot.StartBounds, navigationSettings.framingPadding);
            pivotMarker.Hide();

            var pivot = new PivotService(cameraRig, modelRoot, reset);

            var dragBehaviours = new Dictionary<NavMode, IDragBehaviour>
            {
                [NavMode.Move] = new PanDrag(cameraRig, pivot, modelRoot),
                [NavMode.Rotate] = new RotateDrag(modelRoot, pivot, cameraRig, pivotMarker, navigationSettings)
            };
            var navigation = new NavigationController(dragBehaviours, NavMode.Move,
                cameraRig, modelRoot, pivot, navigationSettings);

            // Step 2 replaces "() => null" with "() => tools.Current".
            _input = new InputRouter(inputActions, navigation, openTool: () => null);

            // Presenters stay alive through the view and service events they subscribe to.
            new HeaderPresenter(headerView, reset);
            new NavModePresenter(navModeTabsView, navigation);
        }

        // Services and the router are plain C#; the bootstrap forwards the frame tick.
        private void Update() => _input?.Tick();

        private void OnDestroy() => _input?.Dispose();
    }
}
