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
using Viewer.Tools.Snapping;

namespace Viewer.Bootstrap
{
    /// <summary>
/// The composition root: the one MonoBehaviour that builds the app when Play starts.
/// 1. It receives the scene objects and assets from its Inspector slots,
/// 2. creates every service, tool and presenter, in dependency order,
/// 3. connects them by passing each one exactly what it needs, and
/// 4. picks each tool's and mode's class from its asset type (the only place that does).
/// After setup it forwards Update to the input router. No singletons, no service locator, no FindObjectOfType.
/// </summary>
    public class ViewerBootstrap : MonoBehaviour
    {
        [Header("Scene")]
        [SerializeField] private CameraRig cameraRig;
        [SerializeField] private ModelRoot modelRoot;
        [SerializeField] private PivotMarker pivotMarker;

        [Header("Input")]
        [SerializeField] private InputActionAsset inputActions;

        [Header("Tools")]
        [Tooltip("The rail, top to bottom. Each asset's type decides which tool it gets.")]
        [SerializeField] private ToolDefinition[] railTools;

        [Header("UI")]
        [SerializeField] private HeaderView headerView;
        [SerializeField] private NavModeTabsView navModeTabsView;
        [SerializeField] private ToolRailView toolRailView;
        [SerializeField] private ToolPanelView toolPanelView;
        [SerializeField] private MessagePanelView messagePanelView;

        //TODO: These may be refactored to SOs later...
        [Header("Tuning")]
        [SerializeField] private NavigationSettings navigationSettings = new();

        [SerializeField] private float modelUnitsToMillimetres = 1000f;
        
        [SerializeField] private SnapSettings snapSettings = new SnapSettings();
        private InputRouter _input;

        // Start, not Awake: every scene object has run its own Awake by now.
        private void Start()
        {
            // Order matters only where one object reads another's state at creation:
            // the camera frames the model's bounds, and the pivot starts at their centre.
            var reset = new ViewerReset();
            modelRoot.Init(reset);
            Debug.Log("Model size in Unity units: " + modelRoot.StartBounds.size);
            cameraRig.Init(reset, modelRoot.StartBounds, navigationSettings.framingPadding);
            pivotMarker.Hide();

            var pivot = new PivotService(cameraRig, modelRoot, reset);
            var snap = new SnapService(modelRoot, cameraRig, snapSettings);
            
            var dragBehaviours = new Dictionary<NavMode, IDragBehaviour>
            {
                [NavMode.Move] = new PanDrag(cameraRig, pivot, modelRoot),
                [NavMode.Rotate] = new RotateDrag(modelRoot, pivot, cameraRig, pivotMarker, navigationSettings)
            };
            var navigation = new NavigationController(dragBehaviours, NavMode.Rotate,
                cameraRig, modelRoot, pivot, navigationSettings);

            // Every rail asset gets exactly one tool, chosen by the asset's type.
            var tools = new ToolController();
            foreach (var definition in railTools) tools.Register(definition, CreateTool(definition));

            _input = new InputRouter(inputActions, navigation, openTool: () => tools.Current);

            // Presenters stay alive through the view and service events they subscribe to.
            new HeaderPresenter(headerView, reset);
            new NavModePresenter(navModeTabsView, navigation);
            new ToolRailPresenter(toolRailView, tools, railTools);
            new ToolPanelPresenter(toolPanelView, messagePanelView, tools);

            // --- Local functions: the only place that maps definition types to classes. ---

            ITool CreateTool(ToolDefinition definition) => definition switch
            {
                MeasureToolDefinition measure => CreateMeasureTool(measure),
                _ => new MockTool(definition)
            };

            MeasureTool CreateMeasureTool(MeasureToolDefinition definition)
            {
                var measureTool = new MeasureTool(definition.modes);
                foreach (var mode in definition.modes) measureTool.Register(mode, CreateMeasureMode(mode));
                return measureTool;
            }

            IMeasureMode CreateMeasureMode(ModeDefinition mode)
            {
                
                switch (mode)
                {
                    case CustomModeDefinition custom:
                        return new CustomDimensionMode(cameraRig, modelRoot, modelUnitsToMillimetres, custom.visualPrefab, snap);
                    
                    default:
                        return new MockMeasureMode(mode);
                }

            };
        }

        // Services and the router are plain C#; the bootstrap forwards the frame tick.
        private void Update()
        {
            _input?.Tick();
        } 

        private void OnDestroy()
        {
            _input?.Dispose();
        } 
    }
}