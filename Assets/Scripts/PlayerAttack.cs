using UnityEngine;

public class PlayerAttack : MonoBehaviour
{
    public GameObject bulletPrefab;
    public float attackInterval = 1f;
    public float detectRange = 6f;
    private float timer;
    public int damage = 1;





    public void UpgradeAttackSpeed(float amount)
    {
        attackInterval = Mathf.Max(0.2f, attackInterval - amount);
    }

    void Update()
    {
        timer += Time.deltaTime;
        if (timer >= attackInterval)
        {
            timer = 0f;
            AttackNearest();
        }
    }

    void AttackNearest()
    {
        // 가장 가까운 적 찾기
        GameObject[] enemies = GameObject.FindGameObjectsWithTag("Enemy");
        GameObject nearest = null;
        float minDist = Mathf.Infinity;

        foreach (GameObject e in enemies)
        {
            float dist = Vector2.Distance(transform.position, e.transform.position);
            if (dist < minDist && dist < detectRange)
            {
                minDist = dist;
                nearest = e;
            }
        }

        if (nearest == null) return;

        // 총알 생성 후 타겟 설정
        GameObject bullet = Instantiate(bulletPrefab, transform.position, Quaternion.identity);
        bullet.GetComponent<MagicBullet>().SetTarget(nearest.transform, damage);
    }
    public void UpgradeDamage(int amount)
    {
        // MagicBullet의 데미지 증가
        damage += amount;
    }

}

