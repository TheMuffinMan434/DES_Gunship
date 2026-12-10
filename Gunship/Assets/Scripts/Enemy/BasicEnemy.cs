using UnityEngine;
using static Main;

public class BasicEnemy : Enemy
{
    
    [SerializeField]
    private float minMoveCooldown = 3.0f;
    [SerializeField]
    private float maxMoveCooldown = 7.0f;
    [SerializeField]
    private float errorRange = 5.0f;

    private Vector3 lastVeclocity;

    private float moveTimer;

    private string[] deathText = { "Kill", "Murderer", "Slaughtered", "He Had a Family!" };

    public override void Awake()
    {
        base.Awake();
        type = EnemyType.Basic;
        moveTimer = 0.0f;
        lastVeclocity = Vector3.zero;
    }

    // Update is called once per frame
    public override void Update()
    {
        moveTimer -= Time.deltaTime;
        if(moveTimer <= 0.0f)
        {
            //Move();
            moveTimer = Random.Range(minMoveCooldown, maxMoveCooldown);
        }
    }

    public override void FixedUpdate()
    {
        lastVeclocity = rb.linearVelocity;
    }

    public override void TakeDamage(float damage)
    {
        base.TakeDamage(damage);
    }

    public override void GetDestroyedBozo()
    {
        target.GetComponent<ShipScript>().IncreaseBasicKills(1);
        Instantiate(Resources.Load<GameObject>("Prefabs/BasicEnemyDeath"), transform.position, Quaternion.identity);
        TextSpawner.InfoText(deathText[Random.Range(0, deathText.Length)], transform.position, 0.75f, Vector3.up * 130.0f);
        Destroy(gameObject);
    }

    private void OnCollisionEnter(Collision collision)
    {
        //If hit by player chaingun
        if(collision.gameObject.layer == 6)
        {
            TakeDamage(1.0f);
        }
        //If hit by player missile
        else if(collision.gameObject.layer == 7)
        {
            TakeDamage(collision.gameObject.GetComponent<Missile>().GetDamage());
        }

        Vector3 force = ((rb.linearVelocity - lastVeclocity) * (1.0f / Time.fixedDeltaTime));
        AddActionToList(new KnockbackAction(0.0f, 0.75f, rb, force));
    }

    private void Move()
    {
        Vector3 targetDirection = target.transform.position - transform.position;
        float targetDistance = targetDirection.magnitude;
        targetDirection = targetDirection.normalized;
        float error = Random.Range(-errorRange, errorRange);
        float angle = Mathf.Atan2(targetDirection.y, targetDirection.x) + (error * Mathf.Deg2Rad);
        Vector3 targetPos = new Vector3(transform.position.x + Mathf.Sin(angle), transform.position.y + Mathf.Cos(angle), transform.position.z);
        targetDirection = targetPos - transform.position;
        rb.AddForce(targetDirection * targetDistance / Time.fixedDeltaTime);
    }
}
