using System.IO;
using System.Threading;
using UnityEngine;
using static Main;

public class BossEnemy : Enemy
{
    [SerializeField]
    private float minMoveTime;
    [SerializeField] 
    private float maxMoveTime;
    [SerializeField]
    private float minVel;
    [SerializeField]
    private float maxVel;

    private float moveTimer;
    private float velocity;
    private Vector3 direction;

    private GameObject parent;

    private struct TelemetryData
    {
        public Vector3 lastPos;
        public float interval, timer, totalTime, distance, damage;
        public string data;
    };
    private TelemetryData tel = new TelemetryData();

    public override void Awake()
    {
        base.Awake();
        type = EnemyType.Boss;
        Physics.IgnoreLayerCollision(8, 9); //Ignore Boss-BossProjectile collsiions
        Physics.IgnoreLayerCollision(9, 9); //Ignore BossProjectile-BossProjectie collisions
        parent = transform.parent.gameObject;
        moveTimer = 0.0f;

        tel.interval = 0.5f;
        tel.lastPos = parent.transform.position;
        tel.timer = 0.0f;
        tel.damage = 0.0f;
        tel.data = "TIME, DISTANCE, POSITION, VELOCITY (mag), HEALTH, DAMAGE, LIMBS\n";
    }

    public override void Update()
    {
        moveTimer -= Time.deltaTime;
        if(moveTimer <= 0.0f && GetHealth() > 0.0f)
        {
            moveTimer = Random.Range(minMoveTime, maxMoveTime);
            velocity = Random.Range(minVel, maxVel);
            direction = (target.transform.position - parent.transform.position).normalized;
        }

        //Update telemetry
        tel.timer += Time.unscaledDeltaTime;
        if(tel.timer >= tel.interval)
        {
            tel.totalTime += tel.timer;
            tel.timer = 0.0f;
            tel.distance += (parent.transform.position - tel.lastPos).magnitude;
            tel.data += tel.totalTime + "," + tel.distance + "," +
                        "(X = " + parent.transform.position.x + " Y = " + parent.transform.position.y + " Z = " + parent.transform.position.z + ")," +
                        "(X = " + velocity * direction.x + " Y = " + velocity * direction.y + " Z = " + velocity * direction.z + ") (" + velocity +")," +
                        GetHealth() + "," + tel.damage + "," + (parent.transform.GetComponentsInChildren<Enemy>().Length - 1) + "\n";
        }
    }

    public override void FixedUpdate()
    {
        parent.transform.position += direction * velocity * Time.fixedDeltaTime;
    }

    public override void TakeDamage(float damage)
    {
        base.TakeDamage(damage);
        tel.damage += damage;
    }

    public override void GetDestroyedBozo()
    {
        WriteTelemetry(tel.data);
        velocity = 0.0f;

        Enemy[] enemies = parent.transform.GetComponentsInChildren<Enemy>();
        float destructionDelay = 0.5f;

        //Add camera shake
        GameObject camera = FindFirstObjectByType<Camera>().gameObject;
        float rampUpDur = destructionDelay * enemies.Length;
        float peakDur = 3.0f;
        float rampDownDur = 1.0f;
        AddActionToList(new ShakeUpAction(0.0f, rampUpDur,
                                        camera.transform.localPosition,
                                        camera.transform.localRotation.eulerAngles.z,
                                        0.025f, 0.025f, 1.0f, camera, Actions.Ease.Linear, false));
        AddActionToList(new ShakeAction(rampUpDur, peakDur,
                                        camera.transform.localPosition,
                                        camera.transform.localRotation.eulerAngles.z,
                                        0.025f, 0.025f, 1.0f, camera, Actions.Ease.Linear, false));
        AddActionToList(new ShakeDownAction(rampUpDur + peakDur, rampDownDur,
                                        camera.transform.localPosition,
                                        camera.transform.localRotation.eulerAngles.z,
                                        0.025f, 0.025f, 1.0f, camera, Actions.Ease.Linear, false));


        int numNotMe = 0;
        for(int i = 0; i < enemies.Length; ++i)
        {
            //Remove collider from all enemies
            Destroy(enemies[i].gameObject.GetComponent<Collider>());
            //Call destruction on all enemies that aren't the head
            if (enemies[i].gameObject != gameObject)
            {
                AddActionToList(new CallbackAction(destructionDelay * numNotMe, enemies[i].GetDestroyedBozo, false));
                ++numNotMe;
            }
        }
        //Destrot the head
        AddActionToList(new CallbackAction(destructionDelay * enemies.Length, DestructionEffect, false));
    }

    public void DestructionEffect()
    {
        Instantiate(Resources.Load<GameObject>("Prefabs/DeathWave"), transform.position, Quaternion.identity);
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
