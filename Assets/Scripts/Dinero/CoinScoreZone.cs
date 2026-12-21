using UnityEngine;
using TMPro;

public class CoinScoreZone : MonoBehaviour
{
    public int bigCoinPoints = 10;
    public int smallCoinPoints = 1;
    public TMP_Text scoreText;

    private int score = 0;

    private void Start()
    {
        UpdateText();
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("BigCoin"))
        {
            AddScore(bigCoinPoints);
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("SmallCoin"))
        {
            AddScore(smallCoinPoints);
            Destroy(other.gameObject);
        }
    }

    private void AddScore(int points)
    {
        score += points;
        Debug.Log("Diners: " + score + "€");
        UpdateText();
    }

    private void UpdateText()
    {
        if (scoreText != null) scoreText.text = "Diners: " + score + "€";
    }
}