using UnityEngine;

public class Spawner : MonoBehaviour
{
    public GameObject spawnPrefab;

    public float spawnInteval = 10f;
    public float spawnTimer = 0f;

    void Start()
    {

    }

    void Update()
    {
        spawnTimer += Time.deltaTime;

        if (spawnTimer > spawnInteval)
        {
            SpawnObject();
            spawnTimer = 0f;
        }
    }

    private void SpawnObject()
    {
        Player player =
        GameObject.FindAnyObjectByType<Player>();

        float playerZ = player.transform.position.z;

        Vector3 randomPos = Vector3.zero;

        randomPos.x = Random.Range(-8, 8);
        randomPos.z = playerZ + 10;

        Instantiate(spawnPrefab, randomPos, transform.rotation);
    }
}