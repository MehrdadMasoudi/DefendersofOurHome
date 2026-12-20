using UnityEngine;

public class CameraShake : MonoBehaviour
{
    private Vector3 basePosition;
    private float remaining;
    private float duration;
    private float magnitude;

    public static CameraShake Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
        basePosition = transform.position;
    }

    private void OnDestroy()
    {
        if (Instance == this) Instance = null;
    }

    public void Shake(float shakeMagnitude, float shakeDuration)
    {
        magnitude = shakeMagnitude;
        duration = shakeDuration;
        remaining = shakeDuration;
    }

    private void LateUpdate()
    {
        if (remaining <= 0f)
        {
            transform.position = basePosition;
            return;
        }

        remaining -= Time.deltaTime;

        Vector2 offset = Random.insideUnitCircle * (magnitude * remaining / duration);
        transform.position = basePosition + new Vector3(offset.x, offset.y, 0f);
    }
}
