using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CanvasManagerHome : MonoBehaviour
{
    #region FIELDS
    [SerializeField] private TextMeshProUGUI bestScoreText;
    #endregion

    #region UNITY_METHODS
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
    #endregion

    #region PUBLIC_METHODS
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
    #endregion
}
