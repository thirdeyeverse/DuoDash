using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    private void Awake()
    {
        Instance = this;
    }

    [Header("Required Scripts")]
    [SerializeField] MenuManager Menu;
    [SerializeField] Spawner SPAWNER;

    [Header("Obstacles Logic")]
    [SerializeField] List<PlayerState> ObstaclesList;
    [SerializeField] float Initial_ObstacleSpeed = 3f, Initial_ScrollSpeed = 0.5f;
    [HideInInspector]
    public float ObstacleSpeed, ScrollSpeed, TempSpeed;
    public float SpeedIncrement = 0.5f;
    public float SpawnInterval = 1f;

    

    [Header("Game Variables")]
    public int Score = 0;
    public int HighScore = 0;
    public int ScoreThreshold = 5;
    public bool isGameRunning = false, GameFinished = false;
    [SerializeField] TextMeshProUGUI ScoreText;

    [Header("Sounds")]
    [SerializeField] AudioSource MySource;
    [SerializeField] AudioClip SoundFile;

    private void Start()
    {
        Menu = MenuManager.Instance;
        ScoreText = Menu.GameScoreText;
    }

    public void GameOver()
    {
        isGameRunning = false;
        GameFinished = true;
        StopAllCoroutines();

        ObstacleSpeed = Initial_ObstacleSpeed;
        ScrollSpeed = Initial_ScrollSpeed;
        TempSpeed = ObstacleSpeed;

        if (Score> HighScore)
        {
            HighScore = Score;
        }

        Menu.GameOver();
        PlaySound();
    }

    public void CollectPoints()
    {
        Score++;
        ScoreText.text = Score.ToString();
        SpeedCalc();
    }


    void SpeedCalc()
    {
        if (Score % ScoreThreshold == 0 && Score != 0)
        {
            
            if (SpawnInterval > 0.3f)
            {
                SpawnInterval -= 0.1f;
            }

            TempSpeed += SpeedIncrement;
            ScrollSpeed += SpeedIncrement / 2;
        }
    }


    void Update()
    {
        ObstacleSpeed = Mathf.Lerp(ObstacleSpeed, TempSpeed, Time.deltaTime * 5f);
    }



    public void StartGame()
    {
        GameFinished = false;
        Score = 0;
        SpawnInterval = 1;
        ObstacleSpeed = Initial_ObstacleSpeed;
        ScrollSpeed = Initial_ScrollSpeed;
        TempSpeed = ObstacleSpeed;
        ScoreText.text = Score.ToString();
        Player.Instance.SetColor();
        InitializeObstacles();

    }

    PlayerState GetNewObstacle()
    {

        // Pick a random number: 0 or 1
        int randomNumber = Random.Range(0, 2); // Max value is 2 but it’s EXCLUSIVE, so only 0 or 1 comes out.

        // Decide the player state based on the random number
        PlayerState randomState;
        if (randomNumber == 0)
        {
            randomState = PlayerState.White; // If number is 0 = White
        }
        else
        {
            randomState = PlayerState.Black; // If number is 1 = Black
        }

        return randomState;
    }
    void InitializeObstacles()
    {
        if(ObstaclesList.Count > 0)
        {
            ObstaclesList.Clear();
        }

        for (int i = 0; i < 3; i++)
        {
            ObstaclesList.Add(GetNewObstacle());
        }

        isGameRunning = true;
        StartCoroutine(SpawnObstacles());
    }

    IEnumerator SpawnObstacles()
    {
        while (isGameRunning)
        {
            yield return new WaitForSeconds(SpawnInterval);
            CreateNewObstacle();
        }
    }

    void CreateNewObstacle()
    {
        SPAWNER.Spawn(ObstaclesList[0]);
        ObstaclesList.RemoveAt(0);
        ObstaclesList.Add(GetNewObstacle());
    }


    void PlaySound()
    {
        MySource.clip = SoundFile;
        SoundManager.Instance.PlaySound(MySource);
    }

}
