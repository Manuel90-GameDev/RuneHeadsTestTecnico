using UnityEngine;

public class GameManager : MonoBehaviour
{
    #region SINGLETON
    public static GameManager Instance { get; private set; }

    void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;

        DontDestroyOnLoad(gameObject);

        LoadRecord();
    }
    #endregion

    #region FIELDS
    private CanvasManagerGame canvasaGameScene;
    private int score = 0;
    [SerializeField] private float duration = 30f;
    private int bestScore = 0;
    #endregion

    #region PROPERTIES
    public CanvasManagerGame CanvasGameScene { get => canvasaGameScene; set => canvasaGameScene = value; }
    public int Score { get => score; set => score = value; }
    public float Duration { get => duration; set => duration = value; }
    public int BestScore { get => bestScore; set => bestScore = value; }
    #endregion

    #region UNITY_METHODS
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    #endregion

    #region PUBLIC_METHODS
    public void AddScore()
    {
        score++;

        canvasaGameScene.UpdateScore(score);
    }

    public void EndGame()
    {
        Time.timeScale = 0f;

        if (score > bestScore)
        {
            bestScore = score;
            PlayerPrefs.SetInt("BestScore", bestScore);
        }

        canvasaGameScene.TimeOut.SetActive(true);
    }
    #endregion

    #region PRIVATE_METHODS
    private void LoadRecord()
    {
        bestScore = PlayerPrefs.GetInt("BestScore", 0);
    }
    #endregion
}
