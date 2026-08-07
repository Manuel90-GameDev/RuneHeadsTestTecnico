using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CanvasManagerHome : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI bestScoreText;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameManager.Instance.LoadRecord();
        bestScoreText.text = GameManager.Instance.BestScore.ToString();
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void ToGameScene()
    {
        Time.timeScale = 1;
        SceneManager.LoadScene("GameScene");
    }

    public void ToResultsScene()
    {
        SceneManager.LoadScene("ResultsScene");
    }

    public void CloseGame()
    {
        Application.Quit();
    }
}
