using UnityEngine;
using TMPro;

public class UIManager : MonoBehaviour
{
    public static UIManager Instance;
    public TextMeshProUGUI hpText;
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI goldText;
    private int score = 0;
    private int gold = 0;

    void Awake()
    {
        Instance = this;
    }

    public void UpdateHP(int current, int max)
    {
        hpText.text = "HP: " + current + " / " + max;
    }

    public void AddScore(int amount)
    {
        score += amount;
        scoreText.text = "Score: " + score;
    }

    public void AddGold(int amount)
    {
        gold += amount;
        goldText.text = "Gold: " + gold;
    }

    public bool SpendGold(int amount)
    {
        if (gold >= amount)
        {
            gold -= amount;
            goldText.text = "Gold: " + gold;
            return true;
        }
        return false;
    }

    public int GetGold() { return gold; }
}

