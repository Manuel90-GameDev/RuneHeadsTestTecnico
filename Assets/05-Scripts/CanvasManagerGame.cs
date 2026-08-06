using TMPro;
using UnityEngine;

public class CanvasManagerGame : MonoBehaviour
{
    [SerializeField] private TextMeshProUGUI testoScore;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GameManager.Instance.CanvasGameScene = this;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void UpdateScore(int value)
    {
        testoScore.text = value.ToString();
    }
}
