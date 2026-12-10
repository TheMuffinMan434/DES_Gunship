using Unity.VisualScripting;
using UnityEngine;

public class EnemySpawner : MonoBehaviour
{
    private GameObject player;
    private GameObject enemyPref;
    private GameObject bossPref;

    [SerializeField]
    private float spawnRadius;
    [SerializeField]
    private float innerRadius;
    [SerializeField]
    private float maxEnemies;

    private bool active;
    private float spawnRate;
    private float spawnTimer;
    //private int enemiesInRange;

    private float bossSpawnTime = 3.0f;
    private float bossSpawnTimer = 0.0f;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("Ship");
        enemyPref = Resources.Load<GameObject>("Prefabs/BasicEnemy");
        bossPref = Resources.Load<GameObject>("Prefabs/Boss");

        //enemiesInRange = 0;

        active = false;
        spawnTimer = 0.0f;
        bossSpawnTimer = bossSpawnTime;
    }


    // Update is called once per frame
    void Update()
    {
        if (active)
        {
            spawnTimer += Time.deltaTime;
            ShipScript shipData = player.GetComponent<ShipScript>();
            spawnRate = shipData.GetHealth() / shipData.GetMaxHealth();
            if(spawnRate * spawnTimer >= 1.0f && transform.childCount < maxEnemies)
            {
                SpawnEnemy();
                spawnTimer = 0.0f;
            }

            if(!FindFirstObjectByType<BossEnemy>())
            {
                bossSpawnTimer -= Time.deltaTime;
                if(bossSpawnTimer <= 0.0f)
                {
                    while(!SpawnBoss()) { }
                    bossSpawnTimer = bossSpawnTime * 2.0f;
                }
            }
        }
    }
    
    private void SpawnEnemy()
    {
        Vector3 center = player.transform.position;
        float angle = Random.Range(0.0f, 360.0f);
        float distance = Random.Range(innerRadius, spawnRadius);
        Vector3 pos = center + new Vector3(Mathf.Sin(Mathf.Deg2Rad * angle) * distance, Mathf.Cos(Mathf.Deg2Rad * angle) * distance, 0.0f);
        GameObject enemy = Instantiate(enemyPref, pos, Quaternion.identity);
        if(!CollidingWithEnemy(enemy))
        {
            enemy.transform.SetParent(transform);
            TextSpawner.InfoText("Spawned", enemy.transform.position, 0.75f, new Vector3(0.0f, 175.0f, 0.0f));
        }
        else
        {
            Destroy(enemy);
        }
    }

    private bool SpawnBoss()
    {
        Vector3 center = player.transform.position;
        float angle = Random.Range(0.0f, 180.0f);
        Vector3 pos = center + new Vector3(Mathf.Sin(Mathf.Deg2Rad * angle) * spawnRadius, Mathf.Cos(Mathf.Deg2Rad * angle) * spawnRadius, 0.0f);
        Instantiate(bossPref, pos, Quaternion.identity);
        return true;
    }

    private bool CollidingWithEnemy(GameObject enemy)
    {
        for(int i = 0; i < transform.childCount; ++i)
        {
            if (enemy.GetComponent<Collider>().bounds.Intersects(transform.GetChild(i).gameObject.GetComponent<Collider>().bounds))
            {
                return true;
            }
        }
        return false;
    }

    public void ClearEnemies()
    {
        active = false;
        spawnTimer = 0.0f;
        Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        foreach(Enemy enemy in enemies)
        {
            Destroy(enemy.gameObject);
        }
    }

    private int CountEnemiesInRange()
    {
        BasicEnemy[] enemies = FindObjectsByType<BasicEnemy>(FindObjectsSortMode.None);
        int count = 0;
        foreach(BasicEnemy en in enemies)
        {
            if((en.transform.position - player.transform.position).magnitude <= spawnRadius)
            {
                ++count;
            }
        }
        return count;
    }

    public void SetActive(bool active)
    {
        this.active = active;
    }
}