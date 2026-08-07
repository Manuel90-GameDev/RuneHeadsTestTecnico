using UnityEngine;

public class Gem : MonoBehaviour
{
    #region UNITY_METHODS
    private void OnTriggerEnter(Collider other)
    {
        if(other.CompareTag("Player"))
        {
            GameManager.Instance.AddScore();
            Destroy(gameObject);
        }
    }
    #endregion
}
