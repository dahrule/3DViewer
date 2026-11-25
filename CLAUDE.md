# B1007 3D Viewer – Unity Developer Technical Test

Prototype 3D viewer for a steel assembly model (B1007), built from supplied UI designs.
The test document is the source of truth for scope: build only what it names.

## Environment
- Unity **2022.3 LTS**, **Universal Render Pipeline (URP 14)**
  - Materials created in code must use URP shaders (e.g. `Universal Render Pipeline/Unlit`),
    never built-in shaders (`Standard`, `Unlit/Color`), or they render pink.
- Input: **Input System package** only (Active Input Handling = New). Never use the old
  `UnityEngine.Input` API.
- UI: **uGUI (Unity UI) + TextMeshPro**
- Packages: URP, Unity UI, TextMeshPro, Input System, Test Framework, Visual Studio Editor.
  Do not add packages without asking.
- Editor: VS Code with the Unity extension
- **No third-party assets or libraries.** Packages published by Unity are allowed.

## How we work
- We build the app **one section at a time**. Only write code for the current section.
  Do not add features, classes or "nice to haves" from later sections unless asked.
- I must be able to explain every line in a review call: keep code simple and readable,
  and explain non-obvious code when you write it.
- Claude cannot see the Unity Editor. Scene, Inspector and prefab work is done by me.
  When a step needs Editor work, tell me exactly what to do (GameObject, component, field).
- Do NOT edit `.unity`, `.prefab`, `.asset`, `.meta` files or `ProjectSettings/` unless I ask.
  Unity generates `.meta` files itself when new scripts appear.

## Architecture (summary)
Layers, top depends on bottom only:
- **App**: `ViewerBootstrapper` (composition root, the only place that wires concrete classes)
- **UI**: Views (MonoBehaviours, touch Unity UI components, no logic) and Presenters
  (plain C#, connect one view to services)
- **Tools**: `ITool`, `ToolManager`, `ToolRegistry`, `ToolDefinition` (ScriptableObject),
  `MockTool`; `Tools.Measure`: `MeasureTool`, `IMeasureMode`, `CustomDimensionMode`,
  `MeasurementStore`, measurement views
- **Scene**: `ModelRoot`, `CameraRig`, `InputRouter`, `NavigationController` (Pan/Rotate modes),
  `PivotService`, `ViewPresetService`, `ResetService`
- **Geometry**: plain C#, no MonoBehaviours: mesh feature extraction (corners, edges), snap rules
- **Core**: interfaces (`IResettable`, `IPointerInputSource`, `IPointerHandler`, ...), `ViewerConfig`

Rules:
- Views → raise C# events. Presenters → call service methods. Services → raise C# events.
  Services never reference UI. Views never contain logic.
- Logic that drives scene feedback (pivot marker, snap cursor, preview) talks to it through
  an interface (`IPivotMarker`, `ISnapCursor`, ...), not the concrete MonoBehaviour.
- The camera only pans and zooms. **Rotation rotates `ModelRoot`**, around the pivot.
- Finished measurements are children of `ModelRoot`; points are stored in model-local space.
- New tools are added by a new `ITool` class + a `ToolDefinition` asset. No edits to
  `ToolManager` or the rail.

## Code conventions
- Namespace matches folder: `Viewer.Core`, `Viewer.Geometry`, `Viewer.Scene`, `Viewer.Tools`,
  `Viewer.Tools.Measure`, `Viewer.UI`, `Viewer.App`. (No assembly definitions yet; keep the
  namespaces clean so they can be added later.)
- Scripts live in `Assets/_Project/Scripts/<Layer>/`.
- No singletons, no `FindObjectOfType`, no static state. Dependencies come from the bootstrapper
  through constructors (plain C#) or an `Init(...)` method (MonoBehaviours).
- `[SerializeField] private` fields, not public fields.
- C# `event Action<...>` for notifications; unsubscribe in `Dispose()` / `OnDestroy()`.
- One class per file, file name = class name.
- Units: 1 Unity unit = 1 metre; display distances in mm.

## Progress
- [ ] 1 Project setup & scene skeleton
- [ ] 2 Model, camera, pan & zoom
- [ ] 3 Rotation & automatic pivot
- [ ] 4 Static UI layout
- [ ] 5 Header & navigation presenters
- [ ] 6 Tools framework + mock tools
- [ ] 7 Measure tool – Custom dimension
- [ ] 8 Snapping
- [ ] 9 View presets (optional)
- [ ] 10 Polish, tests, README
