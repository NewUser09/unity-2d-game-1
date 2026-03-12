using UnityEngine;
using TMPro;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;

    public int coinCount;
    public TextMeshProUGUI coinText;

    public AudioSource sfxSource;
    public AudioClip coinSound;
    public AudioClip jumpSound;

    void Awake()
    {
        instance = this;
    }

    public void AddCoin()
    {
        coinCount++;
        coinText.text = "Coins: " + coinCount;

        sfxSource.PlayOneShot(coinSound);
    }

    public void PlayJumpSound()
    {
        sfxSource.PlayOneShot(jumpSound);
    }
}