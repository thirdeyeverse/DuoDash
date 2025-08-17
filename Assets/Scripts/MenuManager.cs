using System.Collections;
using TMPro;
using UnityEngine;

public class MenuManager : MonoBehaviour
{
    public static MenuManager Instance;

    private void Awake()
    {
        Instance = this;
    }

    [Header("Required Scripts")]
    [SerializeField] GameManager gameManager;
    [SerializeField] SoundManager soundManager;

    [Header("Main Screen")]
    [SerializeField] GameObject Title;
    [SerializeField] GameObject StartScreen;

    [Header("Game Screen")]
    public TextMeshProUGUI GameScoreText;
    public GameObject GameTouchDetector;

    [Header("Game Over Screen")]
    [SerializeField] GameObject GameOverScreen;
    [SerializeField] GameObject RetryButton;
    [SerializeField] TextMeshProUGUI CurrentScoreText,BestScoreText;

    [Header("Info Screen")]
    [SerializeField] GameObject InfoScreen;

    [Header("Sounds")]
    [SerializeField] AudioSource MySource;
    [SerializeField] AudioClip SoundFile;
    [SerializeField] GameObject ON, OFF;


    private void Start()
    {
        gameManager = GameManager.Instance;
        soundManager = SoundManager.Instance;
        StartScreenOpen();
    }

    public void StartScreenOpen()
    {
        Title.SetActive(true);
        StartScreen.SetActive(true);
        GameTouchDetector.SetActive(false);
        Player.Instance.gameObject.SetActive(false);
    }

    public void StartGame()
    {
        Title.SetActive(false);
        StartScreen.SetActive(false);
        GameScoreText.gameObject.SetActive(true);
        Player.Instance.gameObject.SetActive(true);
        GameTouchDetector.SetActive(true);
        gameManager.StartGame();
        PlaySound();
    }


    public void StartInfoScreen()
    {
        Title.SetActive(false);
        StartScreen.SetActive(false);
        GameOverScreen.SetActive(false);
        InfoScreen.SetActive(true);
        PlaySound();
    }

    public void CloseInfoScreen()
    {
        InfoScreen.SetActive(false);
        StartScreenOpen();
        PlaySound();
    }


    public void GameOver()
    {
        Player.Instance.gameObject.SetActive(false);
        GameScoreText.gameObject.SetActive(false);
        GameTouchDetector.SetActive(false);

        Title.SetActive(true);
        GameOverScreen.SetActive(true);
        CurrentScoreText.text = gameManager.Score.ToString();
        BestScoreText.text = $"BEST : {gameManager.HighScore}";

        StartCoroutine(Delay());

        IEnumerator Delay()
        {
            yield return new WaitForSeconds(2f);
            RetryButton.SetActive(true);
        }
    }

    public void CloseGameOverScreen()
    {
        RetryButton.SetActive(false);
        Title.SetActive(false);
        GameOverScreen.SetActive(false);
        CurrentScoreText.text = "";
    }

    public void RestartGame()
    {
        CloseGameOverScreen();
        StartGame();
    }
    void PlaySound()
    {
        MySource.clip = SoundFile;
        soundManager.PlaySound(MySource);
    }


    public void SoundControl()
    {
        bool B = soundManager.Sound;

        B = !B;
        soundManager.SoundUpdate(B);

        if (B)
        {
            ON.SetActive(true);
            OFF.SetActive(false);
        }
        else
        {
            ON.SetActive(false);
            OFF.SetActive(true);
        }

        //ON.SetActive(B);
        //OFF.SetActive(!B);

    }


}
