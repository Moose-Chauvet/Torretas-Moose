using System.Collections;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    [Header("configuracion de Spawner")]
    [SerializeField] private GameObject[] prefabsToSpawn;
    [SerializeField] private float spawnInterval = 2f;
    [SerializeField] private GameObject pointB;

    [Header("Estado")]
    [SerializeField] private bool isSpawning = true;

    void Start()
    {
        StartCoroutine(SpawnCoroutine());
    }

    private IEnumerator SpawnCoroutine()
    {
        while (isSpawning)
        {
            yield return new WaitForSeconds(spawnInterval);
            if (prefabsToSpawn != null && prefabsToSpawn.Length > 0)
            {
                int randomIndex = Random.Range(0, prefabsToSpawn.Length);
                GameObject randomPrefab = prefabsToSpawn[randomIndex];
                GameObject spawnObject = Instantiate(randomPrefab, transform.position, Quaternion.identity);
                MoveEnemy moveScript = spawnObject.GetComponent<MoveEnemy>();
                if (moveScript != null)
                {
                    moveScript.SetDestination(pointB.transform.position);
                }
                else
                    Debug.LogWarning("El prefab no tiene el script");
            }
            else
                Debug.LogWarning("hay errores en el Spawnner");
        }
    }
    public void StopSpawning()
    {
        isSpawning = false;
    }
}