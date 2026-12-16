using UnityEngine;
using UnityEngine.SceneManagement;

public class GameManager : MonoBehaviour
{
    private static GameManager instance;
    public static GameManager Instance => instance;

    [SerializeField] private string titleScene = "Title";
    [SerializeField] private string gameScene = "SampleScene";
    [SerializeField] private string gameOverScene = "GameOver";

    public int startingLives = 3;
    public AudioSource deathSound;
    public AudioSource enemyDeathSound;
    private int _lives = 3;
    public int lives
    {
        get { return _lives; }
        set
        {
            if (value <= 0)
            {
                _lives = 0;
                GameOver();
            }
            else if (value < _lives)
            {
                _lives = value;
                Respawn();
            }
            else
            {
                _lives = value;
            }

            Debug.Log($"Lives have changed to {_lives}");
        }
    }

    private PlayerController player;
    private Vector3 spawnPoint;

    void Awake()
    {
        if (instance == null)
        {
            instance = this;
            DontDestroyOnLoad(gameObject);
            return;
        }

        Destroy(gameObject);
    }

    void Update()
    {
        string currentScene = SceneManager.GetActiveScene().name;

        if (currentScene == titleScene && Input.GetKeyDown(KeyCode.Return))
        {
            StartGame();
        }

        if (currentScene == gameOverScene && Input.GetKeyDown(KeyCode.Escape))
        {
            SceneManager.LoadScene(titleScene);
        }
    }

    public void SetPlayer(PlayerController newPlayer)
    {
        player = newPlayer;
        spawnPoint = newPlayer.transform.position;
    }

    public void StartGame()
    {
        _lives = startingLives;
        SceneManager.LoadScene(gameScene);
    }

    private void Respawn()
    {
        AudioSource gameMusic = GameObject.Find("GameMusic").GetComponent<AudioSource>();
        gameMusic.Stop();
        deathSound.Play();
        gameMusic.PlayDelayed(3.5f);
        if (player == null) return;

        player.transform.position = spawnPoint;
        player.GetComponent<Rigidbody2D>().linearVelocity = Vector2.zero;
    }

    private void GameOver()
    {
        SceneManager.LoadScene(gameOverScene);
    }
}
