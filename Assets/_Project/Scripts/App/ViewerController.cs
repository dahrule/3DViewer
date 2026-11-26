using UnityEngine;

/// <summary>
/// Lives on [Viewer]. Coordinates the other scripts in a fixed order.
/// Loading the first model at start uses the same LoadModel as any future model.
/// </summary>
public class ViewerController : MonoBehaviour
{
    [SerializeField] private GameObject startModel;
    [SerializeField] private ModelController modelController;
    [SerializeField] private CameraController cameraController;
    [SerializeField] private AutoPivot autoPivot;

    private void Awake()
    {
        if (startModel == null) Debug.LogError("[Viewer] Start Model is not assigned.");
        if (modelController == null) Debug.LogError("[Viewer] Model Controller is not assigned.");
        if (cameraController == null) Debug.LogError("[Viewer] Camera Controller is not assigned.");
        if (autoPivot == null) Debug.LogError("[Viewer] Auto Pivot is not assigned.");
    }

    private void Start()
    {
        LoadModel(startModel);
    }

    public void LoadModel(GameObject model)
    {
        if (model == null || modelController == null || cameraController == null || autoPivot == null)
        {
            return;
        }

        Debug.Log($"[Viewer] Loading model '{model.name}'");

        modelController.Unload();
        modelController.Load(model);

        if (modelController.CurrentModel == null)
        {
            return;
        }

        cameraController.Frame(modelController.Bounds);
        autoPivot.ResetToCentre();
    }
}