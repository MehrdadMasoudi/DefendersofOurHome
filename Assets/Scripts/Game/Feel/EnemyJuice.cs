using UnityEngine;

public class EnemyJuice : MonoBehaviour
{
    public enum FaceMode { None, FlipX, Rotate }

    [SerializeField] private Transform visual;
    [SerializeField] private FaceMode faceMode = FaceMode.FlipX;
    [SerializeField] private float popDuration = 0.25f;
    [SerializeField] private float bobHeight = 0.05f;
    [SerializeField] private float stepsPerUnit = 6f;
    [SerializeField] private float squashAmount = 0.08f;

    private Vector3 baseScale;
    private Vector3 lastPosition;
    private float age;
    private float walkPhase;
    private float facing = 1f;

    private void Awake()
    {
        if (visual == null) visual = transform;

        baseScale = visual.localScale;
        lastPosition = transform.position;
        walkPhase = Random.value * Mathf.PI;
    }

    private void Update()
    {
        age += Time.deltaTime;

        Vector3 movement = transform.position - lastPosition;
        lastPosition = transform.position;

        walkPhase += movement.magnitude * stepsPerUnit * Mathf.PI;

        Face(movement);
        Bob();
        Scale();
    }

    private void Face(Vector3 movement)
    {
        if (faceMode == FaceMode.FlipX && Mathf.Abs(movement.x) > 0.0001f)
            facing = movement.x >= 0f ? 1f : -1f;

        if (faceMode == FaceMode.Rotate && movement.sqrMagnitude > 0.00000001f)
            visual.rotation = Quaternion.Euler(0f, 0f, Mathf.Atan2(movement.y, movement.x) * Mathf.Rad2Deg);
    }

    private void Bob()
    {
        if (visual == transform) return;

        visual.localPosition = new Vector3(0f, Mathf.Abs(Mathf.Sin(walkPhase)) * bobHeight, 0f);
    }

    private void Scale()
    {
        float pop = Easing.OutBack(popDuration > 0f ? age / popDuration : 1f);
        float squash = Mathf.Sin(walkPhase * 2f) * squashAmount;

        Vector3 scale = new Vector3(baseScale.x * (1f + squash), baseScale.y * (1f - squash), baseScale.z) * pop;
        if (faceMode == FaceMode.FlipX) scale.x *= facing;

        visual.localScale = scale;
    }
}
