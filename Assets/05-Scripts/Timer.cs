using System.Collections;
using TMPro;
using UnityEngine;

public class Timer : MonoBehaviour
{
    [SerializeField] private float duration = 30f;
    [SerializeField] private TextMeshProUGUI timerText;

    private float timeRemaining;

    private void Start()
    {
        timeRemaining = duration;
        StartCoroutine(TimerRoutine());
    }

    private IEnumerator TimerRoutine()
    {
        while (timeRemaining > 0f)
        {
            timeRemaining -= Time.deltaTime;
            UpdateUI();
            yield return null;
        }

        EndGame();
    }

    private void UpdateUI()
    {
        timerText.text = Mathf.Ceil(timeRemaining).ToString();
    }

    private void EndGame()
    {
        // TODO:
        // rifattorizzare quando si avrà il GameManager:
        // GameManager.Instance.EndGame();

        Debug.Log("Tempo scaduto!");
        Time.timeScale = 0f;
    }
}
