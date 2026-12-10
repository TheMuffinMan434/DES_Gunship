using UnityEngine;

public class Chaingun : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    private GameObject player;
    private GameObject bulletPref;

    private float maxFireRate;
    private float incRate;
    private float decRate;
    private float fireRate;
    private int shotsFired;

    private float maxSpread;

    private float bulletForce;
    private float bulletLife;

    private bool autoFire;

    private float time;
    void Start()
    {
        time = 0.0f;
        shotsFired = 0;
        player = transform.parent.gameObject;
        bulletPref = Resources.Load<GameObject>("Prefabs/Bullet");

        autoFire = false;
    }

    // Update is called once per frame
    void Update()
    {
        float dt = (!player.GetComponentInChildren<Freeze>() && player.GetComponent<ShipScript>().GetHealth() > 0.0f)? Time.deltaTime : 0;
        time += dt;
        if (Input.GetKey(KeyCode.Space) || autoFire)
        {
            fireRate += incRate * dt;
        }
        else
        {
            fireRate -= decRate * dt;
        }
        fireRate = Mathf.Clamp(fireRate, 0.0f, maxFireRate);
        int spawnNum = (int)(fireRate * time);
        if (spawnNum >= 1)
        {
            SpawnBullets(spawnNum);
            time = 0.0f;
        }
    }

    private void SpawnBullets(int num)
    {
        shotsFired += num;
        for(int i = 0; i < num; ++i)
        {
            Vector3 spread = new Vector3(0.0f, 0.0f, Random.Range(-(maxSpread * EasingLibrary.EaseInSqr(fireRate/maxFireRate)), maxSpread * EasingLibrary.EaseInSqr(fireRate / maxFireRate)));
            GameObject bullet = Instantiate(bulletPref, transform.position, Quaternion.Euler(transform.rotation.eulerAngles + spread), transform);
            bullet.transform.localScale = new Vector3(bulletPref.transform.lossyScale.x / transform.lossyScale.x,
                                                      bulletPref.transform.lossyScale.y / transform.lossyScale.y,
                                                      bulletPref.transform.lossyScale.z / transform.lossyScale.z);
            Physics.IgnoreCollision(bullet.GetComponent<Collider>(), player.GetComponent<Collider>());
            Rigidbody playerRB = player.GetComponent<Rigidbody>();
            bullet.GetComponent<Rigidbody>().AddForce(bullet.transform.up * (bulletForce + playerRB.linearVelocity.magnitude / Time.fixedDeltaTime));
            bullet.GetComponent<LifeTime>().SetLifeTime(bulletLife);
        }
    }


    public void SetGunData(ChaingunData data)
    {
        maxFireRate = data.GetMaxFireRate();
        incRate = data.GetIncRate();
        decRate = data.GetDecRate();
        maxSpread = data.GetMaxSpread();
        bulletForce = data.GetBulletForce();
        bulletLife = data.GetBulletLife();
        ResetChaingun();
    }

    public void ResetChaingun()
    {
        fireRate = 0.0f;
        time = 0.0f;
        shotsFired = 0;
    }

    public int GetShotsFired()
    {
        return shotsFired;
    }

    public void SetAutoFire(bool autoFire)
    {
        this.autoFire = autoFire;
    }
}
