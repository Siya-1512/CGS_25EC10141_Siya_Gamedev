using UnityEngine;
using TMPro;
using UnityEngine.UI;


public class GameManager : MonoBehaviour
{
    public int hearts = 3;
    public float timer = 30f;
    public bool gameWon = false;
    public Transform player;
    public TextMeshProUGUI timerText;
    private Vector3 startPosition;
    public GameObject victoryText;
    public Image heart1;
    public Image heart2;
    public Image heart3;
    public bool gameStarted = false;

    public void WinGame()
    {
        gameWon = true;

        victoryText.SetActive(true);

        Debug.Log("YOU ESCAPED!");
    }

    void Start()
    {
        startPosition = player.position;
        UpdateHeartsUI();
    }

    void UpdateHeartsUI()
    {
        heart1.enabled = hearts >= 1;
        heart2.enabled = hearts >= 2;
        heart3.enabled = hearts >= 3;
    }

    void Update()
    {
        if (!gameStarted)
            return;

        if (gameWon)
            return;
        if (gameWon)
            return;

        timer -= Time.deltaTime;

        timerText.text = Mathf.Ceil(timer).ToString();

        if (timer <= 0)
        {
            
            hearts--;
            UpdateHeartsUI();
            Debug.Log("Heart Lost!");
            player.position = startPosition;
            timer = 30f;

            if (hearts <= 0)
            {
                Debug.Log("GAME OVER");
                gameWon = true;
                return;
            }
        }
    }
}