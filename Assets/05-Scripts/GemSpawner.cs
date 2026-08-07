using System.Collections;
using UnityEngine;

public class GemSpawner : MonoBehaviour
{
    #region FIELDS
    [SerializeField] private Transform[] spawnPoints;
    [SerializeField] private GameObject gemPrefab;
    [SerializeField] private float spawnInterval = 2f;
    [SerializeField] private float gemLifetime = 5f;
    private bool canSpawn = true;
    #endregion

    #region UNITY_METHODS
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        StartCoroutine(SpawnRoutine());
    }

    // Update is called once per frame
    void Update()
    {
        
    }
    #endregion

    #region PRIVATE_METHODS
    private IEnumerator SpawnRoutine()
    {
        while (canSpawn)
        {
            yield return new WaitForSeconds(spawnInterval);

            SpawnGem();
        }
    }

    private void SpawnGem()
    {
        Transform point = spawnPoints[Random.Range(0, spawnPoints.Length)];

        GameObject gem = Instantiate(gemPrefab,point.position,Quaternion.identity);

        Destroy(gem, gemLifetime);
    }
    #endregion
}
