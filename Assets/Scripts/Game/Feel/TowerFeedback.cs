using UnityEngine;

public class TowerFeedback : MonoBehaviour
{
    private const float PulseDuration = 0.35f;

    [SerializeField] private Tower tower;
    [SerializeField] private Transform visual;
    [SerializeField] private Transform turret;
    [SerializeField] private float popDuration = 0.3f;
    [SerializeField] private float punchAmount = 0.15f;
    [SerializeField] private float punchDuration = 0.12f;
    [SerializeField] private float pulseAmount = 0.25f;
    [SerializeField] private float turnSpeed = 20f;

    private Vector3 baseScale;
    private float popAge;
    private float punchLeft;
    private float pulseLeft;
    private float aimAngle;
    private float currentAngle;

    private void Awake()
    {
        if (tower == null) tower = GetComponent<Tower>();
        if (visual == null) visual = transform;

        baseScale = visual.localScale;
    }

    private void OnEnable()
    {
        popAge = 0f;
        tower.Fired += OnFired;
        tower.Upgraded += OnUpgraded;
    }

    private void OnDisable()
    {
        tower.Fired -= OnFired;
        tower.Upgraded -= OnUpgraded;
    }

    private void Update()
    {
        popAge += Time.deltaTime;
        punchLeft = Mathf.Max(0f, punchLeft - Time.deltaTime);
        pulseLeft = Mathf.Max(0f, pulseLeft - Time.deltaTime);

        visual.localScale = baseScale * CurrentScale();
        TurnTurret();
    }

    private void OnFired(Vector3 targetPosition)
    {
        punchLeft = punchDuration;

        Vector3 direction = targetPosition - transform.position;
        aimAngle = Mathf.Atan2(direction.y, direction.x) * Mathf.Rad2Deg;
    }

    private void OnUpgraded()
    {
        pulseLeft = PulseDuration;
    }

    private float CurrentScale()
    {
        float pop = Easing.OutBack(popDuration > 0f ? popAge / popDuration : 1f);
        float punch = punchDuration > 0f ? punchAmount * punchLeft / punchDuration : 0f;
        float pulse = Mathf.Sin(pulseLeft / PulseDuration * Mathf.PI) * pulseAmount;

        return pop * (1f + punch + pulse);
    }

    private void TurnTurret()
    {
        if (turret == null) return;

        float blend = 1f - Mathf.Exp(-turnSpeed * Time.deltaTime);
        currentAngle = Mathf.LerpAngle(currentAngle, aimAngle, blend);
        turret.rotation = Quaternion.Euler(0f, 0f, currentAngle);
    }
}
