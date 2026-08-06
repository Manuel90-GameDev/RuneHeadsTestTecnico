using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CanvasManagerGame : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI testoScore;
    [SerializeField] private TextMeshProUGUI timerText;
    [SerializeField] private GameObject timeOutGameObject;
    [SerializeField] private TextMeshProUGUI finalScore;

    public GameObject TimeOut { get => timeOutGameObject; set => timeOutGameObject = value; }

    private float timeRemaining;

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

    public void ReloadGame()
    {
        Time.timeScale = 1f;
        GameManager.Instance.Score = 0;
        SceneManager.LoadScene("GameScene");
    }

    public void ToHomeScene()
    {
        Time.timeScale = 1f;
        GameManager.Instance.Score = 0;
        SceneManager.LoadScene("HomeScene");
    }

    public void UpdateScore(int value)
    {
        testoScore.text = value.ToString();

        finalScore.text = value.ToString();
    }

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
}
