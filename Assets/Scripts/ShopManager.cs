using UnityEngine;
using TMPro;

public class ShopManager : MonoBehaviour
{
    public static ShopManager Instance;
    public GameObject shopPanel;

    private PlayerHealth playerHealth;
    private PlayerAttack playerAttack;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        playerHealth = FindObjectOfType<PlayerHealth>();
        playerAttack = FindObjectOfType<PlayerAttack>();
        shopPanel.SetActive(false);
    }

    void Update()
    {
        // G키로 상점 열기/닫기
        if (Input.GetKeyDown(KeyCode.G))
        {
            shopPanel.SetActive(!shopPanel.activeSelf);
            Time.timeScale = shopPanel.activeSelf ? 0f : 1f;
        }
    }

    public void BuyMaxHP()
    {
        if (UIManager.Instance.SpendGold(20))
        {
            playerHealth.UpgradeMaxHp(2);
            Debug.Log("최대 HP +2");
        }
        else Debug.Log("골드 부족!");
    }

    public void BuyDamage()
    {
        if (UIManager.Instance.SpendGold(20))
        {
            playerAttack.UpgradeDamage(1);
            Debug.Log("데미지 +1");
        }
        else Debug.Log("골드 부족!");
    }

    public void BuyAttackSpeed()
    {
        if (UIManager.Instance.SpendGold(20))
        {
            playerAttack.UpgradeAttackSpeed(0.2f);
            Debug.Log("공격속도 +0.2");
        }
        else Debug.Log("골드 부족!");
    }
}