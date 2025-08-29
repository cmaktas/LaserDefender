using UnityEngine;

/// Calculates and exposes the world bounds of the main camera.
/// Use this to constrain player movement or control spawn regions.
public class CameraBoundsService : MonoBehaviour
{
    public static CameraBoundsService Instance { get; private set; }

    [SerializeField] private Camera mainCamera;

    public Vector2 MinBounds { get; private set; }
    public Vector2 MaxBounds { get; private set; }

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        if (mainCamera == null)
            mainCamera = Camera.main;

        UpdateBounds();
    }

    private void UpdateBounds()
    {
        Vector3 min = mainCamera.ViewportToWorldPoint(new Vector3(0f, 0f, mainCamera.nearClipPlane));
        Vector3 max = mainCamera.ViewportToWorldPoint(new Vector3(1f, 1f, mainCamera.nearClipPlane));

        MinBounds = new Vector2(min.x, min.y);
        MaxBounds = new Vector2(max.x, max.y);
    }
}
