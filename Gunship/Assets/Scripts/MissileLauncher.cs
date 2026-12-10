using UnityEngine;

public class MissileLauncher : MonoBehaviour
{
    private GameObject player;
    private GameObject missilePref;
    private MissileData missileData;

    private float launchCooldown;
    private float cooldown;

    private int numMissiles;
    private float outwardDurration;
    private float launchForce;
    private float missileLife;
    private int numLaunched;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private void Awake()
    {
        player = GameObject.Find("Ship");
        missilePref = Resources.Load<GameObject>("Prefabs/Missile");
        numLaunched = 0;
    }

    // Update is called once per frame
    void Update()
    {
        cooldown -= Time.deltaTime;
        if(cooldown <= 0.0f)
        {
            cooldown = 0.0f;
            if(Input.GetKeyDown(KeyCode.Return) && player.GetComponent<ShipScript>().GetHealth() > 0.0f && !player.GetComponentInChildren<Freeze>())
            {
                //Debug.Log("Spawning Missiles");
                SpawnMissiles();
                cooldown = launchCooldown;
            }
        }
    }


    private void SpawnMissiles()
    {
        ++numLaunched;
        for(int i = 0; i < numMissiles; ++i)
        {
            SpawnMissile(i % 2 == 0? transform.right : -transform.right);
        }
    }

    private void SpawnMissile(Vector3 launchDirection)
    {
        //Create new missile
        GameObject newMissile = Instantiate(missilePref, transform);
        newMissile.transform.localScale = new Vector3(missilePref.transform.lossyScale.x / transform.lossyScale.x, 
                                                      missilePref.transform.lossyScale.y / transform.lossyScale.y, 
                                                      missilePref.transform.lossyScale.z / transform.lossyScale.z);
        Physics.IgnoreCollision(newMissile.GetComponent<Collider>(), player.GetComponent<Collider>());
        //Set individual missile data
        newMissile.GetComponent<LifeTime>().SetLifeTime(missileLife);
        Missile missileComp = newMissile.GetComponent<Missile>();
        missileComp.StartLaunch(launchDirection, missileData.GetLaunchForce(), outwardDurration, FindClosestEnemy());
    }

    public void SetMissileData(MissileData data)
    {
        missileData = data;
        launchCooldown = data.GetCooldown();
        numMissiles = data.GetNumMissiles();
        outwardDurration = data.GetOutwardDurration();
        missileLife = data.GetMissileLife();
        ResetLauncher();
    }

    public void ResetLauncher()
    {
        cooldown = 0.0f;
        numLaunched = 0;
    }

    public void AutoCallsLaunch()
    {
        if (cooldown <= 0.0f)
        {
            cooldown = 0.0f;
            if (player.GetComponent<ShipScript>().GetHealth() > 0.0f && !player.GetComponentInChildren<Freeze>())
            {
                //Debug.Log("Spawning Missiles");
                SpawnMissiles();
                cooldown = launchCooldown;
            }
        }
    }

    public int GetMissilesLaunched()
    {
        return numLaunched;
    }

    private GameObject FindClosestEnemy()
    {
        float minDist = float.MaxValue;
        GameObject closest = null;

        Enemy[] enemies = FindObjectsByType<Enemy>(FindObjectsSortMode.None);
        //GameObject enemySpawner = GameObject.Find("EnemySpawner");
        for(int i = 0; i < enemies.Length; ++i)
        {
            float dist = (enemies[i].gameObject.transform.position - transform.position).magnitude;
            if(dist < minDist)
            {
                minDist = dist;
                closest = enemies[i].gameObject;
            }
        }
        return closest;
    }    
}
