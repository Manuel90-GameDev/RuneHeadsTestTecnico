using TMPro;
using UnityEngine;
using UnityEngine.SceneManagement;

public class CanvasManagerResult : MonoBehaviour
{
    #region FIELDS
    [SerializeField] private TextMeshProUGUI finalScoreText;
    [SerializeField] private TextMeshProUGUI bestScoreText;
    [SerializeField] private TextMeshProUGUI recordMessage;
    #endregion

    #region UNITY_METHODS
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        int score = GameManager.Instance.Score;
        int best = GameManager.Instance.BestScore;

        //recordMessage.text = score > best ? "Nuovo record" : "Non hai fatto un nuovo record";

        if (score > best)
        {
            GameManager.Instance.BestScore = score;
            PlayerPrefs.SetInt("BestScore", score);
            recordMessage.text = "Nuovo record";
            GameManager.Instance.Score = 0;
        }
        else
        {
            recordMessage.text = "Non hai fatto un nuovo record";
            GameManager.Instance.Score = 0;
        }

        finalScoreText.text = score.ToString();
        bestScoreText.text = best.ToString();

    }

    // Update is called once per frame
    void Update()
    {
        
    }
    #endregion

    #region PUBLIC_METHODS
    public void ToHomeScene()
    {
        SceneManager.LoadScene("HomeScene");
    }
    #endregion
}
