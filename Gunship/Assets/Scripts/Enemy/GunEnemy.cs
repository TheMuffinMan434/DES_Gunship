using Unity.VisualScripting;
using UnityEngine;
using static Main;

public class GunEnemy : Enemy
{
    [SerializeField]
    private float rotOrigin;
    [SerializeField]
    private float maxRotation;
    [SerializeField]
    private float fireRate;
    [SerializeField]
    private float range;
    [SerializeField]
    private float bulletForce;
    [SerializeField]
    private float lerpTime;

    private Transform parent;
    private Transform nozle;
    private GameObject bulletPref;
    
    //Shooting
    private bool inRange;
    private float fireTimer;

    //Lerp position
    private float time;
    private float lastTargetRot;
    private float targetRot;
    private float currentRot;

    private struct TelemetryData
    {
        public float interval, timer, totalTime, damage;
        public int shots;
        public string data;
    };
    private TelemetryData tel = new TelemetryData();
    public override void Awake()
    {
        base.Awake();
        type = EnemyType.Gun;

        parent = transform.parent;
        nozle = transform.GetChild(0);
        bulletPref = Resources.Load<GameObject>("Prefabs/Bullet");

        currentRot = rotOrigin;
        targetRot = currentRot;
        lastTargetRot = currentRot;

        tel.interval = 0.5f;
        tel.timer = 0.0f;
        tel.totalTime = 0.0f;
        tel.damage = 0.0f;
        tel.shots = 0;
        tel.data = "TIME, ROTATION, HEALTH, DAMAGE, SHOTS\n";
    }

    public override void Update()
    {
        RotateTowardsPlayer();
        UpdateWeapon();

        //Update telemetry
        tel.timer += Time.unscaledDeltaTime;
        if (tel.timer >= tel.interval)
        {
            tel.totalTime += tel.timer;
            tel.timer = 0.0f;
            tel.data += tel.totalTime + "," + transform.rotation.z.ToString("F3") + "," + GetHealth() + "," + tel.damage  + "," + tel.shots + "\n";
        }
    }

    public override void FixedUpdate()
    {
        
    }

    private void UpdateWeapon()
    {
        if(inRange)
        {
            fireTimer += Time.deltaTime;
            int numToSpawn = (int)(fireRate * fireTimer);
            for(int i = 0; i < numToSpawn; ++i)
            {
                fireTimer = 0.0f;
                ++tel.shots;

                GameObject bullet = Instantiate(bulletPref, nozle.position, parent.rotation);
                bullet.layer = 9;
                bullet.GetComponent<Rigidbody>().AddForce(bullet.transform.up * (bulletForce/* + playerRB.linearVelocity.magnitude / Time.fixedDeltaTime*/));
                bullet.GetComponent<LifeTime>().SetLifeTime(5.0f);
            }
        }
    }

    private void RotateTowardsPlayer()
    {
        float halfRoation = maxRotation / 2.0f;
        float upperRotEdge = parent.parent.transform.rotation.eulerAngles.z + rotOrigin + halfRoation;
        float lowerRotEdge = parent.parent.transform.rotation.eulerAngles.z + rotOrigin - halfRoation;
        float maxDist = Vector3.Angle(parent.up, new Vector3(Mathf.Cos((upperRotEdge + 90.0f) * Mathf.Deg2Rad), Mathf.Sin((upperRotEdge + 90.0f) * Mathf.Deg2Rad), 0.0f)) * Mathf.Sign(Vector3.Cross(parent.up, new Vector3(Mathf.Cos((upperRotEdge + 90.0f) * Mathf.Deg2Rad), Mathf.Sin((upperRotEdge + 90.0f) * Mathf.Deg2Rad), 0.0f)).z);
        float minDist = Vector3.Angle(parent.up, new Vector3(Mathf.Cos((lowerRotEdge + 90.0f) * Mathf.Deg2Rad), Mathf.Sin((lowerRotEdge + 90.0f) * Mathf.Deg2Rad), 0.0f)) * Mathf.Sign(Vector3.Cross(parent.up, new Vector3(Mathf.Cos((lowerRotEdge + 90.0f) * Mathf.Deg2Rad), Mathf.Sin((lowerRotEdge + 90.0f) * Mathf.Deg2Rad), 0.0f)).z);

        Debug.DrawLine(parent.transform.position, parent.transform.position + new Vector3(Mathf.Cos((upperRotEdge + 90.0f) * Mathf.Deg2Rad), Mathf.Sin((upperRotEdge + 90.0f) * Mathf.Deg2Rad), 0.0f));
        Debug.DrawLine(parent.transform.position, parent.transform.position + new Vector3(Mathf.Cos((lowerRotEdge + 90.0f) * Mathf.Deg2Rad), Mathf.Sin((lowerRotEdge + 90.0f) * Mathf.Deg2Rad), 0.0f));
        //Debug.DrawLine(parent.transform.position, parent.transform.position + new Vector3(Mathf.Cos((parent.parent.transform.rotation.eulerAngles.z + rotOrigin) * Mathf.Deg2Rad), Mathf.Sin((parent.parent.transform.rotation.eulerAngles.z + rotOrigin) * Mathf.Deg2Rad), 0.0f));

        //Calculate the amount needed to rotate to face the target
        Vector3 toTarget = target.transform.position - parent.transform.position;
        float angleBetween = Vector3.Angle(parent.up, toTarget) * Mathf.Sign(Vector3.Cross(parent.up, toTarget).z);
        if (angleBetween < minDist)
        {
            angleBetween = minDist;
            inRange = false;
        }
        else if (angleBetween > maxDist)
        {
            angleBetween = maxDist;
            inRange = false;
        }
        else if (toTarget.magnitude > range)
        {
            inRange = false;
        }
        else
        {
            inRange = true;
        }

        //Lerp to target rotation
        targetRot = parent.rotation.eulerAngles.z + angleBetween;
        if(targetRot != lastTargetRot) { time = 0.0f; }
        time += Time.deltaTime;
        if(time > lerpTime) { time = lerpTime; }
        currentRot = currentRot + (targetRot - currentRot) * (time / lerpTime);
        parent.rotation = Quaternion.Euler(0.0f, 0.0f, currentRot);
        lastTargetRot = targetRot;
    }

    public override void TakeDamage(float damage)
    {
        base.TakeDamage(damage);
        tel.damage += damage;
    }

    public override void GetDestroyedBozo()
    {
        WriteTelemetry(tel.data);

        Instantiate(Resources.Load<GameObject>("Prefabs/BasicEnemyDeath"), transform.position, Quaternion.identity);
        Destroy(parent.gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        //If hit by player chaingun
        if (collision.gameObject.layer == 6)
        {
            TakeDamage(1.0f);
        }
        //If hit by player missile
        else if (collision.gameObject.layer == 7)
        {
            TakeDamage(collision.gameObject.GetComponent<Missile>().GetDamage());
        }
    }
}
