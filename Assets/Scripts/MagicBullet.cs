using UnityEngine;

public class MagicBullet : MonoBehaviour
{
    public float speed = 8f;
    public int damage = 1;
    private Transform target;

    public void SetTarget(Transform t, int dmg)
    {
        target = t;
        damage = dmg;
    }

    void Update()
    {
        if (target == null)
        {
            Destroy(gameObject);
            return;
        }

        // 타겟 방향으로 이동
        Vector2 dir = (target.position - transform.position).normalized;
        transform.position += (Vector3)(dir * speed * Time.deltaTime);

        // 타겟과 가까워지면 삭제
        if (Vector2.Distance(transform.position, target.position) < 0.2f)
        {
            target.GetComponent<Enemy>()?.TakeDamage(damage);
            Destroy(gameObject);
        }
    }
}

