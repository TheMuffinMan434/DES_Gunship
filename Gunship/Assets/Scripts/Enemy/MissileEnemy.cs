using UnityEngine;
using static Main;

public class MissileEnemy : Enemy
{
    [SerializeField]
    private float rotOrigin;
    [SerializeField]
    private float maxRotation;
    [SerializeField]
    private float lerpDuration;
    [SerializeField]
    private Missile.MissileType missileType;
    [SerializeField]
    private float launchCooldown;
    [SerializeField]
    private float initalLaunchTime;
    [SerializeField]
    private float launchForce;
    [SerializeField]
    private float launchDuration;
    [SerializeField]
    private float maxMissileLife;

    private GameObject missilePref;
    private Transform parent;

    private bool inRange;
    private float launchTimer;

    private float currentRot;
    private float targetRot;
    private float lastTargetRot;
    private float lerpTime;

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
        type = EnemyType.Missile;

        launchTimer = initalLaunchTime;

        parent = transform.parent;

        switch(missileType)
        {
            case Missile.MissileType.Regular:
                missilePref = Resources.Load<GameObject>("Prefabs/Missile");
                break;
            case Missile.MissileType.Ice:
                missilePref = Resources.Load<GameObject>("Prefabs/IceMissile");
                break;
            case Missile.MissileType.Fire:
                missilePref = Resources.Load<GameObject>("Prefabs/FireMissile");
                break;
        }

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
        
        launchTimer -= Time.deltaTime;
        if(launchTimer <= 0.0f && target && inRange)
        {
            LaunchMissile();
            launchTimer = launchCooldown;
            ++tel.shots;
        }

        //Update telemetry
        tel.timer += Time.unscaledDeltaTime;
        if (tel.timer >= tel.interval)
        {
            tel.totalTime += tel.timer;
            tel.timer = 0.0f;
            tel.data += tel.totalTime + "," + transform.rotation.z.ToString("F3") + "," + GetHealth() + "," + tel.damage + "," + tel.shots + "\n";
        }
    }

    public override void FixedUpdate()
    {
        
    }

    private void LaunchMissile()
    {
        GameObject newMissile = Instantiate(missilePref, transform.position, transform.rotation);
        //newMissile.transform.rotation = Quaternion.Euler(0.0f, 0.0f, 180.0f);
        newMissile.layer = 9;
        newMissile.GetComponent<LifeTime>().SetLifeTime(maxMissileLife);
        Missile missileComp = newMissile.GetComponent<Missile>();
        missileComp.StartLaunch(transform.up, launchForce, launchDuration, target);
    }

    private void RotateTowardsPlayer()
    {
        float halfRoation = maxRotation / 2.0f;
        float upperRotEdge = parent.parent.transform.rotation.eulerAngles.z + rotOrigin + halfRoation;
        float lowerRotEdge = parent.parent.transform.rotation.eulerAngles.z + rotOrigin - halfRoation;
        float maxDist = Vector3.Angle(transform.up, new Vector3(Mathf.Cos((upperRotEdge + 90.0f) * Mathf.Deg2Rad), Mathf.Sin((upperRotEdge + 90.0f) * Mathf.Deg2Rad), 0.0f)) * Mathf.Sign(Vector3.Cross(transform.up, new Vector3(Mathf.Cos((upperRotEdge + 90.0f) * Mathf.Deg2Rad), Mathf.Sin((upperRotEdge + 90.0f) * Mathf.Deg2Rad), 0.0f)).z);
        float minDist = Vector3.Angle(transform.up, new Vector3(Mathf.Cos((lowerRotEdge + 90.0f) * Mathf.Deg2Rad), Mathf.Sin((lowerRotEdge + 90.0f) * Mathf.Deg2Rad), 0.0f)) * Mathf.Sign(Vector3.Cross(transform.up, new Vector3(Mathf.Cos((lowerRotEdge + 90.0f) * Mathf.Deg2Rad), Mathf.Sin((lowerRotEdge + 90.0f) * Mathf.Deg2Rad), 0.0f)).z);

        Debug.DrawLine(parent.transform.position, parent.transform.position + new Vector3(Mathf.Cos((upperRotEdge + 90.0f) * Mathf.Deg2Rad), Mathf.Sin((upperRotEdge + 90.0f) * Mathf.Deg2Rad), 0.0f));
        Debug.DrawLine(parent.transform.position, parent.transform.position + new Vector3(Mathf.Cos((lowerRotEdge + 90.0f) * Mathf.Deg2Rad), Mathf.Sin((lowerRotEdge + 90.0f) * Mathf.Deg2Rad), 0.0f));
        //Debug.DrawLine(parent.transform.position, parent.transform.position + new Vector3(Mathf.Cos((parent.parent.transform.rotation.eulerAngles.z + rotOrigin) * Mathf.Deg2Rad), Mathf.Sin((parent.parent.transform.rotation.eulerAngles.z + rotOrigin) * Mathf.Deg2Rad), 0.0f));

        //Calculate amount needed to rotate to face player
        Vector3 toTarget = target.transform.position - parent.transform.position;
        float angleBetween = Vector3.Angle(transform.up, toTarget) * Mathf.Sign(Vector3.Cross(transform.up, toTarget).z);
        if (angleBetween < minDist)
        {
            angleBetween = minDist;
            inRange = false;
        }
        else if(angleBetween > maxDist)
        {
            angleBetween = maxDist;
            inRange = false;
        }
        else
        {
            inRange = true;
        }    
        
        //Lerp to target rotation
        targetRot = parent.rotation.eulerAngles.z + angleBetween;
        if (targetRot != lastTargetRot) { lerpTime = 0.0f; }
        lerpTime += Time.deltaTime;
        if (lerpTime > lerpDuration) { lerpTime = lerpDuration; }
        currentRot = currentRot + (targetRot - currentRot) * (lerpTime / lerpDuration);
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
