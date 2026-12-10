using System.IO;
using UnityEngine;
using static Main;

public class HealthEnemy : Enemy
{
    [SerializeField]
    private float healRate;
    [SerializeField]
    private float lagTime;
    private Transform parent;
    private Vector3 homeBase;
    private Vector3 lastHomeBase;
    private Vector3 lastPos;

    private struct TelemetryData
    {
        public float interval, timer, totalTime, damage, healed;
        public string data;
    };
    private TelemetryData tel = new TelemetryData();
    public override void Awake()
    {
        base.Awake();
        type = EnemyType.Healer;
        parent = transform.parent;
        homeBase = transform.localPosition;
        lastHomeBase = homeBase;
        lastPos = transform.position;

        tel.interval = 0.5f;
        tel.timer = 0.0f;
        tel.totalTime = 0.0f;
        tel.damage = 0.0f;
        tel.healed = 0.0f;
        tel.data = "TIME, HEALTH, DAMAGE, HEALED\n";
    }

    public override void Update()
    {
        Enemy mostBeat = null;
        float worstPercent = float.MaxValue;
        Enemy[] enemies = parent.GetComponentsInChildren<Enemy>();
        foreach(Enemy en in enemies)
        {
            float percent = en.GetHealth() / en.GetMaxHealth();
            if (percent < 1.0f && percent > 0.0f && percent < worstPercent)
            {
                worstPercent = percent;
                mostBeat = en;
            }
        }

        if(mostBeat)
        {
            float newHealth = mostBeat.GetHealth();
            newHealth += mostBeat.GetMaxHealth() * healRate * Time.deltaTime;
            if(newHealth > mostBeat.GetMaxHealth())
            {
                newHealth = mostBeat.GetMaxHealth();
            }
            //Debug.Log("Healing " + mostBeat.name + " from: " + mostBeat.GetHealth() + " to: " + newHealth);
            tel.healed += (newHealth - mostBeat.GetHealth());
            mostBeat.SetHealth(newHealth);
        }

        //Update telemetry
        tel.timer += Time.unscaledDeltaTime;
        if (tel.timer >= tel.interval)
        {
            tel.totalTime += tel.timer;
            tel.timer = 0.0f;
            tel.data += tel.totalTime + "," + GetHealth() + "," + tel.damage + "," + tel.healed + "\n";
        }
    }

    public override void FixedUpdate()
    {
        if(transform.position != lastPos)
        {
            transform.position = lastPos;
        }
        if(transform.localPosition != homeBase)
        {
            Vector3 toHome = homeBase - transform.localPosition;
            float velocity = toHome.magnitude / lagTime;
            transform.localPosition += toHome.normalized * velocity * Time.fixedDeltaTime;
        }
        lastPos = transform.position;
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
        Destroy(gameObject);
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
