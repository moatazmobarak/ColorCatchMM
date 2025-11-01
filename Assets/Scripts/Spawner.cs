using UnityEngine;

public class Spawner : MonoBehaviour
{
    [Header("Spawn Settings")]
    public GameObject collectiblePrefab; 
    public float spawnRate = 2f;         
    public int maxCollectibles = 20;      
    public Vector3 areaSize = new Vector3(10, 0, 10);

    private float nextSpawnTime = 0f;

    void Update()
    {
 
        int currentCount = GameObject.FindGameObjectsWithTag("Collectible").Length;


        if (Time.time >= nextSpawnTime && currentCount < maxCollectibles)
        {
            SpawnCollectible();
            nextSpawnTime = Time.time + spawnRate;
        }
    }

void SpawnCollectible()
{
    Vector3 pos = new Vector3(
        Random.Range(-areaSize.x, areaSize.x),
        1f,
        Random.Range(-areaSize.z, areaSize.z)
    );

    GameObject obj = Instantiate(collectiblePrefab, pos, Quaternion.identity);


    obj.tag = "Collectible";

    Renderer r = obj.GetComponent<Renderer>();
    if (r == null) r = obj.GetComponentInChildren<Renderer>();
    Color[] colors = { Color.red, Color.green, Color.blue };
    Color randomColor = colors[Random.Range(0, colors.Length)];
    if (r != null)
        r.material.color = randomColor;


    Collectible c = obj.GetComponent<Collectible>();
    if (c == null) c = obj.GetComponentInChildren<Collectible>();
    if (c == null) c = obj.GetComponentInParent<Collectible>();

    if (c != null)
        c.colorType = randomColor;
    else
        Debug.LogWarning("Spawned collectible has no Collectible component on root/children/parents.");
}


    void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireCube(Vector3.zero, areaSize * 2);
    }
}
