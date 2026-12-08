using UnityEngine;

public class Projectile : MonoBehaviour
{
    private Enemy target;
    private float damage;
    private float speed;
    private Vector3 aimPoint;

    public void Launch(Enemy newTarget, float newDamage, float newSpeed)
    {
        target = newTarget;
        damage = newDamage;
        speed = newSpeed;
        aimPoint = target.transform.position;
    }

    private void Update()
    {
        if (target != null) aimPoint = target.transform.position;

        transform.position = Vector3.MoveTowards(transform.position, aimPoint, speed * Time.deltaTime);

        if (Vector3.Distance(transform.position, aimPoint) > 0.01f) return;

        Hit();
    }

    private void Hit()
    {
        if (target != null) target.TakeDamage(damage);
        Destroy(gameObject);
    }
}
