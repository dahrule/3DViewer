using UnityEngine;

/// <summary>
/// Lives on ModelRoot (an empty container that is always in the scene).
/// Loads a model as a child, centres it, and prepares it for raycasts.
/// Works for any model: never uses part names, count or position.
/// </summary>
public class ModelController : MonoBehaviour
{
    [SerializeField] private string modelLayerName = "Model";

    private GameObject currentModel;

    /// <summary>The model currently loaded, or null.</summary>
    public GameObject CurrentModel => currentModel;

    /// <summary>Combined world-space bounds of the loaded model, computed when asked.</summary>
    public Bounds Bounds => CalculateBounds();

    public void Load(GameObject modelAsset)
    {
        if (modelAsset == null)
        {
            Debug.LogError("[Model] Load called with no model asset.");
            return;
        }

        // Start from a clean container: no rotation, at its own origin.
        transform.localPosition = Vector3.zero;
        transform.localRotation = Quaternion.identity;

        currentModel = Instantiate(modelAsset, transform);
        currentModel.name = modelAsset.name;
        currentModel.transform.localPosition = Vector3.zero;
        currentModel.transform.localRotation = Quaternion.identity;

        int partCount = AddCollidersAndLayer();
        if (partCount == 0)
        {
            Debug.LogError($"[Model] '{modelAsset.name}' has no meshes.");
            return;
        }

        CentreModel();

        Debug.Log($"[Model] Loaded '{currentModel.name}' with {partCount} parts. Bounds size = {Bounds.size}");
    }

    /// <summary>
    /// Turn the model around a world-space point. ModelRoot moves and rotates;
    /// the model and the measurements turn with it because they are children.
    /// </summary>
    public void RotateAround(Vector3 worldPoint, Vector3 worldAxis, float angleDegrees)
    {
        transform.RotateAround(worldPoint, worldAxis, angleDegrees);
    }

    public void Unload()
    {
        if (currentModel == null)
        {
            return;
        }

        Debug.Log($"[Model] Unloading '{currentModel.name}'");
        Destroy(currentModel);
        currentModel = null;
    }

    // Every MeshFilter is a part: give it a collider so the mouse can hit it.
    private int AddCollidersAndLayer()
    {
        int layer = LayerMask.NameToLayer(modelLayerName);
        if (layer < 0)
        {
            Debug.LogError($"[Model] Layer '{modelLayerName}' does not exist. Add it in Project Settings > Tags and Layers.");
        }

        int partCount = 0;
        foreach (MeshFilter filter in currentModel.GetComponentsInChildren<MeshFilter>())
        {
            if (filter.sharedMesh == null)
            {
                continue;
            }

            MeshCollider meshCollider = filter.gameObject.AddComponent<MeshCollider>();
            meshCollider.sharedMesh = filter.sharedMesh;
            partCount++;
        }

        if (layer >= 0)
        {
            foreach (Transform child in currentModel.GetComponentsInChildren<Transform>())
            {
                child.gameObject.layer = layer;
            }
        }

        return partCount;
    }

    // Move the model (not ModelRoot) so the centre of its bounds sits on ModelRoot's position.
    private void CentreModel()
    {
        Bounds bounds = CalculateBounds();
        Vector3 offset = transform.position - bounds.center;
        currentModel.transform.position += offset;
    }

    private Bounds CalculateBounds()
    {
        if (currentModel == null)
        {
            return new Bounds(transform.position, Vector3.zero);
        }

        Renderer[] renderers = currentModel.GetComponentsInChildren<Renderer>();
        if (renderers.Length == 0)
        {
            return new Bounds(transform.position, Vector3.zero);
        }

        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++)
        {
            bounds.Encapsulate(renderers[i].bounds);
        }

        return bounds;
    }
}