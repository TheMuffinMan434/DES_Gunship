using Unity.VisualScripting;
using UnityEngine;
using static Main;

public class FistEnemy : Enemy
{
    [SerializeField]
    private float angleFOV;
    [SerializeField]
    private float rangeFOV;
    [SerializeField]
    private float punchDuration;
    [SerializeField]
    private float returnVel;

    private enum PunchState { Idle, Attacking, Returning };
    private string[] stateNames = { "Idle", "Attacking", "Returning" };
    private PunchState state = PunchState.Idle;

    private Transform parent;
    private Vector3 homeBase;
    private Color circleColor;

    private float curVel;
    private float maxVel;
    private float curAccel;
    private float maxAccel;
    private float jerk;
    private float drag;
    private float punchTime;

    private struct TelemetryData
    {
        public float interval, timer, totalTime, damage;
        public int attacks;
        public string data;
    };
    private TelemetryData tel = new TelemetryData();
    public override void Awake()
    {
        base.Awake();
        type = EnemyType.Fist;

        parent = transform.parent;
        homeBase = transform.localPosition;
        circleColor = Color.white;

        curVel = 0.0f;
        curAccel = 0.0f;
        punchTime = 0.0f;

        tel.interval = 0.5f;
        tel.timer = 0.0f;
        tel.totalTime = 0.0f;
        tel.damage = 0.0f;
        tel.attacks = 0;
        tel.data = "TIME, HEALTH, DAMAGE, STATE, ATTACKS\n";
    }
   
    public override void Update()
    {

        //Update telemetry
        tel.timer += Time.unscaledDeltaTime;
        if (tel.timer >= tel.interval)
        {
            tel.totalTime += tel.timer;
            tel.timer = 0.0f;
            tel.data += tel.totalTime + "," + GetHealth() + "," + tel.damage + "," + stateNames[(int)state] + "," + tel.attacks + "\n";
        }
    }

    public override void FixedUpdate()
    {
        switch(state)
        {
            case PunchState.Idle:
                if(CanAttack())
                {
                    state = PunchState.Attacking;
                    punchTime = 0.0f;
                    maxVel = (target.transform.position - parent.position).magnitude / punchDuration;
                    maxAccel = maxVel * 10.0f;
                    jerk = maxAccel * 10.0f;
                    drag = maxAccel / maxVel;
                    ++tel.attacks;
                }
                break;
            case PunchState.Attacking:
                Punch();
                break;
            case PunchState.Returning:
                if(Return() == true)
                {
                    state = PunchState.Idle;

                }
                break;
        }
    }

    
    private bool CanAttack()
    {
        circleColor = Color.white;
        bool targetInRange = CheckInRange();

        //Debug draw
        DebugDrawCircle(rangeFOV, transform.position, circleColor, 50);
        float currentRot = transform.rotation.eulerAngles.z + 90.0f;
        float angleAdjust = angleFOV / 2.0f;
        Vector3 plusEnd = new Vector3(transform.position.x + (Mathf.Cos((currentRot + angleAdjust) * Mathf.Deg2Rad)) * rangeFOV,
                                      transform.position.y + (Mathf.Sin((currentRot + angleAdjust) * Mathf.Deg2Rad)) * rangeFOV,
                                      transform.position.z);
        Vector3 negEnd = new Vector3(transform.position.x + (Mathf.Cos((currentRot - angleAdjust) * Mathf.Deg2Rad)) * rangeFOV,
                                      transform.position.y + (Mathf.Sin((currentRot - angleAdjust) * Mathf.Deg2Rad)) * rangeFOV,
                                      transform.position.z);
        Debug.DrawLine(transform.position, plusEnd, targetInRange ? Color.red : Color.white);
        Debug.DrawLine(transform.position, negEnd, targetInRange ? Color.red : Color.white);
        //End debug draw
        if(!targetInRange) { return false; }

        FistEnemy[] punchers = parent.transform.parent.GetComponentsInChildren<FistEnemy>();
        if (punchers.Length > 1)
        {
            foreach (FistEnemy en in punchers)
            {
                if (en.gameObject != gameObject && en.GetPunchState() == PunchState.Attacking)
                {
                    return false;
                }
            }
        }
        return true;
    }

    //Check if the target is in range
    private bool CheckInRange()
    {
        Vector3 toTarget = target.transform.position - parent.position;
        if (toTarget.magnitude > rangeFOV) { return false; }

        circleColor = Color.red;
        float angleBetween = Vector3.Angle(transform.up, toTarget);
        if(angleBetween <= angleFOV / 2.0f) { return true; }
        return false;
    }

    private void Punch()
    {
        punchTime += Time.fixedDeltaTime;
        if (punchTime >= punchDuration)
        {
            state = PunchState.Returning;
        }
        else
        {
            curAccel += (jerk * Time.fixedDeltaTime);
            if (curAccel > maxAccel) { curAccel = maxAccel; }

            curVel += (curAccel * Time.fixedDeltaTime);
            if(curVel > maxVel) { curVel = maxVel; }
            transform.position += transform.up * curVel * Time.fixedDeltaTime;
            //transform.position += transform.up * curVel * -drag * Time.fixedDeltaTime * Time.fixedDeltaTime;
        }
    }

    private bool Return()
    {
        Vector3 trajectory = parent.transform.position - transform.position;
        if (trajectory.magnitude < returnVel * Time.fixedDeltaTime)
        {
            transform.localPosition = homeBase;
            return true;
        }
        trajectory.Normalize();
        transform.position += trajectory * returnVel * Time.fixedDeltaTime;
        return transform.localPosition == homeBase;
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

    private PunchState GetPunchState()
    {
        return state;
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
