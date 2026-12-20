using UnityEngine;
using TMPro;

public class PlayerCollect : MonoBehaviour
{
    public TextMeshProUGUI coinText;
    public int healAmount = 1;

    public AudioClip coinSfx;

    private int coins;
    private PlayerHealth playerHealth;

    void Start()
    {
        playerHealth = GetComponent<PlayerHealth>();
    }
    
    private void OnTriggerEnter2D(Collider2D collision)
    {
        if(collision.CompareTag("Coin"))
        {
            CollectCoins(collision.gameObject);
        }
        else if (collision.CompareTag("Health"))
        {
            CollectHealth(collision.gameObject);
        }
    }

    void CollectCoins(GameObject item)
    {
        AudioManager.Instance.PlaySound(coinSfx);
        coins++;
        UpdateCoinText();
        Destroy(item);
    }

    void CollectHealth(GameObject item)
    {
        playerHealth.Heal(healAmount);
        Destroy(item);
    }

    void UpdateCoinText()
    {
        coinText.text = coins.ToString();
    }

}