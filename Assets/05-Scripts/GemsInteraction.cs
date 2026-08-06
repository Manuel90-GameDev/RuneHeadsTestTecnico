using TMPro;
using UnityEngine;

public class GemsInteraction : MonoBehaviour
{
    /*
     * TODO:
     * rifattorizzare quando si avrà il GameManager:
     * - Il CanvasManager avrà il compito di aggiornare lo score
     * - Le Gemme devono rilevare le collisioni con il Player
     */

    [SerializeField] private TextMeshProUGUI scoreText;
    int score = 0;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Gem"))
        {
            AddScore();
            Destroy(other.gameObject);
        }
    }

    private void AddScore()
    {
        score++;
        scoreText.text = score.ToString();
    }
}
