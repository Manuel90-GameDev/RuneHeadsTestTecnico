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
    }
    #endregion

    #region FIELDS
    private CanvasManagerGame canvasaGameScene;
    private int score = 0;
    [SerializeField] private float duration = 30f;
    #endregion

    #region PROPERTIES
    public CanvasManagerGame CanvasGameScene { get => canvasaGameScene; set => canvasaGameScene = value; }
    public int Score { get => score; set => score = value; }
    public float Duration { get => duration; set => duration = value; }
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

        //TODO:
        /* Aprire una schermata per:
         * - ricominciare la partita
         * - tornare alla home
         * - mostra il punteggio totalizzato
         * 
         * Successivamente deve aggiornare il PlayerPref quando ci sarà
         */

        canvasaGameScene.TimeOut.SetActive(true);
    }
    #endregion

    #region PRIVATE_METHODS
    #endregion
}
