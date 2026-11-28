using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;
using Viewer.Core;
using Viewer.InputRouting;
using Viewer.Navigation;
using Viewer.Tools;
using Viewer.Tools.Measure;
using Viewer.Tools.Mock;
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

        [Header("Tools")]
        [Tooltip("The rail, top to bottom: Camber, Visuals, Measure, Capture.")]
        [SerializeField] private ToolDefinition[] railTools;

        [Tooltip("The rail entry that gets the real Measure tool. Must also be in Rail Tools.")]
        [SerializeField] private ToolDefinition measureToolDefinition;

        [Tooltip("Measure panel buttons, top to bottom. The first is the default mode (Custom).")]
        [SerializeField] private ModeDefinition[] measureModes;

        [Header("UI")]
        [SerializeField] private HeaderView headerView;
        [SerializeField] private NavModeTabsView navModeTabsView;
        [SerializeField] private ToolRailView toolRailView;
        [SerializeField] private ToolPanelView toolPanelView;
        [SerializeField] private MessagePanelView messagePanelView;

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

            // Measure: real modes are registered first (Custom arrives in a later part);
            // every mode still without a behaviour gets a mock.
            var measure = new MeasureTool(measureModes);
            foreach (var mode in measureModes)
            {
                if (!measure.IsRegistered(mode)) measure.Register(mode, new MockMeasureMode(mode));
            }

            // Tools: real tools first, then a mock for every rail entry still without one.
            var tools = new ToolController();
            tools.Register(measureToolDefinition, measure);
            foreach (var definition in railTools)
            {
                if (!tools.IsRegistered(definition)) tools.Register(definition, new MockTool(definition));
            }

            _input = new InputRouter(inputActions, navigation, openTool: () => tools.Current);

            // Presenters stay alive through the view and service events they subscribe to.
            new HeaderPresenter(headerView, reset);
            new NavModePresenter(navModeTabsView, navigation);
            new ToolRailPresenter(toolRailView, tools, railTools);
            new ToolPanelPresenter(toolPanelView, messagePanelView, tools);
        }

        // Services and the router are plain C#; the bootstrap forwards the frame tick.
        private void Update() => _input?.Tick();

        private void OnDestroy() => _input?.Dispose();
    }
}