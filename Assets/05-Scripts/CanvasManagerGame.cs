using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CanvasManagerGame : MonoBehaviour
{
    #region FIELDS
    [SerializeField] private TextMeshProUGUI testoScore;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private GameObject timeOutGameObject;
    [SerializeField] private TextMeshProUGUI finalScore;
    private float timeRemaining;
    #endregion

    #region PROPERTIES
    public GameObject TimeOut { get => timeOutGameObject; set => timeOutGameObject = value; }
    #endregion

    #region UNITY_METHODS
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameManager.Instance.CanvasGameScene = this;

        timeRemaining = GameManager.Instance.Duration;
        StartCoroutine(TimerRoutine());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    #endregion

    #region PUBLIC_METHODS
    public void ReloadGame()
    {
        Time.timeScale = 1f;
        GameManager.Instance.Score = 0;
        SceneManager.LoadScene("GameScene");
    }

    public void ToResultScene()
    {
        Time.timeScale = 1f;
        SceneManager.LoadScene("ResultsScene");
    }

    public void UpdateScore(int value)
    {
        testoScore.text = value.ToString();

        finalScore.text = value.ToString();
    }
    #endregion

    #region PRIVATE_MEGHODS
    private IEnumerator TimerRoutine()
    {
        while (timeRemaining > 0f)
        {
            timeRemaining -= Time.deltaTime;
            UpdateUI();
            yield return null;
        }

        GameManager.Instance.EndGame();
    }

    private void UpdateUI()
    {
        timerText.text = Mathf.Ceil(timeRemaining).ToString();
    }
    #endregion
}
