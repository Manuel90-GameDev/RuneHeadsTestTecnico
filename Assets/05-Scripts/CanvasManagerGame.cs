using System.Collections;
using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CanvasManagerGame : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI testoScore;
    [SerializeField] private TextMeshProUGUI timerText;
    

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
        SceneManager.LoadScene("GameScene");
    }

    public void ToHomeScene()
    {
        SceneManager.LoadScene("GameScene");
    }

    public void UpdateScore(int value)
    {
        testoScore.text = value.ToString();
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
