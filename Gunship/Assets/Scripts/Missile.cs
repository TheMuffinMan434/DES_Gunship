using Unity.VisualScripting;
using UnityEngine;

public class Missile : MonoBehaviour
{
    public enum MissileType { Regular, Ice, Fire};
    [SerializeField]
    private MissileType missileType;

    private GameObject target;
    private Rigidbody rb;

    private bool movingOut;
    private float opposingForce;

    private float timer;

    private const float maxLinVel = 20.0f;
    private const float maxLinAccel = 18.0f;
    private const float linJerk = 18.0f;
    private float linAccel;

    private const float maxRotVel = 3.0f;
    private const float maxRotAccel = 1.5f;
    private const float rotJerk = 0.75f;
    private float rotAccel;
    private float prevSign = 1.0f;

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    private void FixedUpdate()
    {
        if(movingOut)
        {
            timer -= Time.fixedDeltaTime;
            if(timer > 0.0f)
            {
                rb.AddForce(opposingForce * rb.linearVelocity.normalized);
            }
            else 
            { 
                movingOut = false;
                timer = 0.0f;
            }
        }
        else
        {
            PursureTarget();
        }
    }

    private void PursureTarget()
    {
        linAccel += linJerk * Time.fixedDeltaTime;
        if (linAccel > maxLinAccel) { linAccel = maxLinAccel; }
        rb.AddForce(transform.up * linAccel);
        rb.AddForce(rb.linearVelocity * -(maxLinAccel / maxLinVel));

        //rotate towards target
        if(target && !target.IsDestroyed())
        {
            Vector3 targetDirection = (target.transform.position - transform.position).normalized;
            float direction = Mathf.Sign(Vector3.Cross(transform.up, targetDirection).z);
            //Debug.Log(direction);
            if(prevSign != direction)
            {
                rotAccel = 0.0f;
                prevSign = direction;
            }
            rotAccel += rotJerk * direction * Time.fixedDeltaTime;
            if (rotAccel > maxRotAccel) { rotAccel = maxRotAccel; }
            if (rotAccel < -maxRotAccel) { rotAccel = -maxRotAccel; }
            rb.AddTorque(transform.forward * rotAccel);
        }
        rb.AddTorque(rb.angularVelocity * -(maxRotAccel / maxRotVel));
    }

    public void StartLaunch(Vector3 launchDirection, float force, float durration, GameObject target)
    {
        opposingForce = -(force * Time.fixedDeltaTime) / durration;
        timer = durration;
        movingOut = true;
        gameObject.GetComponent<Rigidbody>().AddForce(launchDirection * force);
        this.target = target;
    }

    public void SetTarget(GameObject target)
    { 
        this.target = target; 
    }

    public float GetDamage()
    {
        return 5.0f;
    }

    private void OnCollisionEnter(Collision collision)
    {
        if (missileType == MissileType.Regular) { return; }
        else if (missileType == MissileType.Ice)
        {
            Instantiate(Resources.Load<GameObject>("Prefabs/Freeze"), collision.transform);
        }
        else if (missileType == MissileType.Fire) 
        {
            Instantiate(Resources.Load<GameObject>("Prefabs/Burn"), collision.transform);
        }
    }
}
