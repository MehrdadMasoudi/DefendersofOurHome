using UnityEngine;

[RequireComponent(typeof(Camera))]
public class CameraFit : MonoBehaviour
{
    private const float DesignAspect = 16f / 9f;

    private Camera view;
    private float designSize;

    private void Awake()
    {
        view = GetComponent<Camera>();
        designSize = view.orthographicSize;
        Apply();
    }

    private void Update() => Apply();

    private void Apply() => view.orthographicSize = designSize * Mathf.Max(1f, DesignAspect / view.aspect);
}
