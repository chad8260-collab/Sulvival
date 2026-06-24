using UnityEngine;
using UnityEngine.SceneManagement;

public class PlayerHealth : MonoBehaviour
{
    public int maxHp = 5;
    private int currentHp;

    void Start()
    {
        currentHp = maxHp;
        UIManager.Instance.UpdateHP(currentHp, maxHp);
    }

    public void TakeDamage(int damage)
    {
        currentHp -= damage;
        UIManager.Instance.UpdateHP(currentHp, maxHp);
        if (currentHp <= 0) Die();
    }

    void Die()
    {
        SceneManager.LoadScene(SceneManager.GetActiveScene().name);
    }
    public void UpgradeMaxHp(int amount)
    {
        maxHp += amount;
        currentHp += amount;
        UIManager.Instance.UpdateHP(currentHp, maxHp);
    }

}

