using System.IO;
using UnityEngine;
using static Main;

public class ShipScript : MonoBehaviour
{
    private ShipDataScript currentShip;
    [SerializeField]
    private Color hurtColor;
    [SerializeField]
    private float maxHurtEmissionRate;
    private ParticleSystem.EmissionModule damageEmittor;

    private Rigidbody rb;
    private Chaingun gun;
    private MissileLauncher launcher;
    private float dragForce;
    private float dragForceRot;
    private float currentLinAccel;
    private float currentRotAccel;
    private Vector3 previousForward;

    private float damageTimer;
    private ParticleSystem trailEmittor;

    //Health/Healthbar
    private float maxHealth;
    private float currentHealth;
    private GameObject mainHealthBar;
    private GameObject subHealthBar;
    private float currentSubHealth;
    private float subHealthTimer;
    private const float subHealthTime = 5.0f;

    private bool autopilot;
    private struct AutomaticPilot
    {
        public enum ThrottleState { Idle, Accelerate, Decelerate };
        public enum DirectionState { None, Left, Right};
        public enum ChaingunState { Idle, Fire }

        public ThrottleState throttle;
        public float[] throtStateRates;
        public DirectionState rotator;
        public float[] rotStateRates;
        public ChaingunState chaingun;
        public float[] chaingunStateRates;

        public float throtDurMax;
        public float throtDurMin;
        public float throtTimer;

        public float rotDurMax;
        public float rotDurMin;
        public float rotTimer;

        public float gunDurMax;
        public float gunDurMin;
        public float gunTimer;

        public float missileDur;
        public float missileTimer;
    }
    private AutomaticPilot automaticPilot;

    private struct Telemetry
    {
        public Telemetry(string file, float interval)
        {
            this.file = file;
            this.interval = interval;
            lastPosition = Vector3.zero;
            distance = 0.0f;
            totalTime = 0.0f;
            timer = 0.0f;
            healthLost = 0.0f;
            kills = 0;
            deaths = 0;
            data = "TIME, DISTANCE, POSITION, ROTATION, LIN VEL (mag), ROT VEL, LIN ACCEL, ROT ACCEL, SHOTS, MISSILES, HEALTH, DAMAGE, BASIC KILLS, DEATHS \n";
        }
        public string file { get; }
        public float interval { get; }
        public Vector3 lastPosition;
        public float distance, totalTime, timer, healthLost;
        public int kills, deaths;
        public string data;
    }
    private Telemetry tel;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Awake()
    {
        //Make sure missiles and bullets don't hit each other
        Physics.IgnoreLayerCollision(6, 6);
        Physics.IgnoreLayerCollision(7, 7);
        Physics.IgnoreLayerCollision(6, 7);

        damageEmittor = transform.Find("DamageParticles").GetComponent<ParticleSystem>().emission;
        damageEmittor.rateOverTime = 0;
        damageTimer = 0.0f;

        previousForward = transform.up;

        rb = GetComponent<Rigidbody>();
        gun = GetComponentInChildren<Chaingun>();
        launcher = GetComponentInChildren<MissileLauncher>();
        mainHealthBar = GameObject.Find("CurrentHealth");
        subHealthBar = GameObject.Find("UnderHealth");
        trailEmittor = transform.Find("Trail").GetComponent<ParticleSystem>();
        trailEmittor.Pause();

        tel = new Telemetry("PlayerData.csv", 0.5f);

        //Initialilze automatic pilot
        automaticPilot.throttle = AutomaticPilot.ThrottleState.Idle;
        automaticPilot.throtStateRates = new float[3] { 0.2f, 0.8f, 0.0f };
        automaticPilot.rotator = AutomaticPilot.DirectionState.None;
        automaticPilot.rotStateRates = new float[3] { 0.6f, 0.2f, 0.2f };
        automaticPilot.chaingun = AutomaticPilot.ChaingunState.Idle;
        automaticPilot.chaingunStateRates = new float[2] { 0.1f, 0.9f };
        automaticPilot.throtTimer = 0.0f;
        automaticPilot.rotTimer = 0.0f;
        automaticPilot.gunTimer = 0.0f;
        automaticPilot.missileDur = 3.0f;
        automaticPilot.missileTimer = 0.0f;
    }

    // Update is called once per frame
    void Update()
    {
        if (damageTimer > 0.0f) 
        { 
            damageTimer -= Time.deltaTime;
        }

        if (subHealthTimer < subHealthTime && currentSubHealth != currentHealth)
        {
            subHealthTimer += Time.deltaTime;
            if (subHealthTimer > subHealthTime) { subHealthTimer = subHealthTime; }
            float percent = subHealthTimer / subHealthTime;
            currentSubHealth = currentSubHealth + (currentHealth - currentSubHealth) * percent;
            subHealthBar.GetComponent<BarFill>().FillPercent(currentSubHealth / maxHealth);
        }

        if(currentHealth < maxHealth && currentHealth > 0.0f) { Recover(); }

        //Update telemetry data
        tel.timer += Time.unscaledDeltaTime;
        if(tel.timer >= tel.interval)
        {
            tel.totalTime += tel.timer;
            tel.timer = 0.0f;

            tel.distance += (tel.lastPosition - transform.position).magnitude;
            tel.data += tel.totalTime + "," + tel.distance.ToString("F3") + 
                ",( X=" + transform.position.x + " Y=" + transform.position.y + " Z=" + transform.position.z + ")" +
                ",( X=" + transform.rotation.eulerAngles.x + " Y=" + transform.rotation.eulerAngles.y + " Z=" + transform.rotation.eulerAngles.z + ")" +
                ",( X=" + rb.linearVelocity.x + " Y=" + rb.linearVelocity.y + " Z=" + rb.linearVelocity.z + ")" + "(" + rb.linearVelocity.magnitude.ToString("F3") + ")" +
                ",( X=" + rb.angularVelocity.x + " Y=" + rb.angularVelocity.y + " Z=" + rb.angularVelocity.z + ")" +
                "," + currentLinAccel.ToString("F3") + "," + currentRotAccel.ToString("F3") +
                "," + gun.GetShotsFired() + "," + launcher.GetMissilesLaunched() + "," + currentHealth + "," + tel.healthLost + "," + tel.kills + "," + tel.deaths + "\n";
            tel.lastPosition = transform.position;
        }

        if(autopilot)
        {
            UpdateControlStates();
        }
    }

    private void FixedUpdate()
    {
        if(damageTimer <= 0.0f && !GetComponentInChildren<Freeze>() && currentHealth > 0.0f)
        {
            UpdatePosition(Time.fixedDeltaTime);
        }
    }

    private void UpdatePosition(float dt)
    {

        if (!autopilot)
        {
            if (Input.GetKey(KeyCode.W))
            {
                ApplyLinearForce(currentShip.GetJerk(), dt);
            }
            else if (Input.GetKey(KeyCode.S))
            {
                Decelerate(dt);
            }
            else
            {
                //rigidbody.AddForce(rigidbody.linearVelocity * -currentShip.GetMaxVel() * 0.001f); // Apply decceleration
                currentLinAccel = 0.0f;
                rb.AddForce(rb.linearVelocity * -(dragForce / 4.0f));
            }


            if (Input.GetKey(KeyCode.A) && !Input.GetKey(KeyCode.D))
            {
                ApplyRotationalForce(currentShip.GetRotationalJerk(), dt);
            }
            else if (Input.GetKey(KeyCode.D) && !Input.GetKey(KeyCode.A))
            {
                ApplyRotationalForce(-currentShip.GetRotationalJerk(), dt);
            }
            else
            {
                currentRotAccel = 0.0f;
                rb.angularVelocity = Vector3.zero;
            }
        }
        else
        {
            //Automate
            switch(automaticPilot.throttle)
            {
                case AutomaticPilot.ThrottleState.Idle:
                    currentLinAccel = 0.0f;
                    rb.AddForce(rb.linearVelocity * -(dragForce / 4.0f));
                    break;
                case AutomaticPilot.ThrottleState.Accelerate:
                    ApplyLinearForce(currentShip.GetJerk(), dt);
                    break;
                case AutomaticPilot.ThrottleState.Decelerate:
                    Decelerate(dt);
                    break;
            }

            switch(automaticPilot.rotator)
            {
                case AutomaticPilot.DirectionState.None:
                    currentRotAccel = 0.0f;
                    rb.angularVelocity = Vector3.zero;
                    break;
                case AutomaticPilot.DirectionState.Left:
                    ApplyRotationalForce(currentShip.GetRotationalJerk(), dt);
                    break;
                case AutomaticPilot.DirectionState.Right:
                    ApplyRotationalForce(-currentShip.GetRotationalJerk(), dt);
                    break;
            }
        }
    }

    private void ApplyLinearForce(float jerk, float dt)
    {
        //Rigidbody rigidbody = GetComponent<Rigidbody>();
        float maxAccel = currentShip.GetMaxAccel();
        currentLinAccel += jerk * dt;

        if (currentLinAccel > maxAccel) 
        { 
            currentLinAccel = maxAccel; 
        }
        else if(currentLinAccel < 0)
        {
            currentLinAccel = 0;
        }

        Vector3 force = transform.up * currentLinAccel;
        rb.AddForce(force);
        rb.AddForce(rb.linearVelocity * -dragForce);
    }

    private void Decelerate(float dt)
    {
        currentLinAccel -= currentShip.GetJerk() * dt;
        if (currentLinAccel < 0.0f) { currentLinAccel = 0.0f; }
        rb.AddForce(rb.linearVelocity * -currentLinAccel);
        rb.AddForce(rb.linearVelocity * -dragForce * 2.0f);
    }

    private void ApplyRotationalForce(float jerk, float dt)
    {
        Rigidbody rigidbody = GetComponent<Rigidbody>();
        float maxRotAccel = currentShip.GetMaxRotAccel();
        currentRotAccel += jerk * dt;

        if(currentRotAccel > maxRotAccel)
        {
            currentRotAccel = maxRotAccel;
        }
        if(currentRotAccel < -maxRotAccel)
        {
            currentRotAccel = -maxRotAccel;
        }

        Vector3 force = transform.forward * currentRotAccel;
        rigidbody.AddTorque(force);
        rigidbody.AddTorque(rigidbody.angularVelocity * -dragForceRot);

        //Vector3 correctionVector = (transform.up + ((transform.up - previousForward) * 0.5f)).normalized;
        /*Debug.Log(correctionVector.ToString());
        //Vector3 correctionVector = (transform.up - rigidbody.linearVelocity.normalized).normalized;*/
        //rigidbody.AddForce(correctionVector * currentShip.GetMaxAccel());
        //rigidbody.AddForce(correctionVector * -dragForce);
        //previousForward = transform.up;
    }

    public void TakeDamage(float damage)
    {
        //Take Damage
        currentHealth -= damage;
        tel.healthLost += damage;
        
        if(currentHealth < 0.0f) 
        {
            currentHealth = 0.0f;
            ++tel.deaths;
            PlayerDeathSequence();
        }

        //If at 25% health or bellow enter bullet time
        Time.timeScale = currentHealth / maxHealth <= 0.25f && currentHealth > 0.0f? (currentHealth / maxHealth) + 0.5f : 1.0f;

        //Add effects
        damageEmittor.rateOverTime = maxHurtEmissionRate * (1 - currentHealth / maxHealth);
        AddActionToList(new ChangeColorAction(0.0f, 0.5f, hurtColor, Color.white, gameObject, Actions.Ease.Ease_In_Sqr, false));
        mainHealthBar.GetComponent<BarFill>().FillPercent(currentHealth / maxHealth);
        subHealthTimer = 0.0f;
        currentLinAccel = 0.0f;
        currentRotAccel = 0.0f;
    }

    private void Recover()
    {
        float newHealth = currentHealth + (maxHealth * currentShip.GetRecoveryRate() * Time.deltaTime);
        if(currentSubHealth == currentHealth)
        {
            currentSubHealth = newHealth;
            subHealthBar.GetComponent<BarFill>().FillPercent(currentSubHealth / maxHealth);
        }
        currentHealth = newHealth;
        mainHealthBar.GetComponent<BarFill>().FillPercent(currentHealth / maxHealth);
        if(currentHealth / maxHealth > 0.25f) { Time.timeScale = 1.0f; }
        damageEmittor.rateOverTime = maxHurtEmissionRate * (1 - currentHealth / maxHealth);
    }

    public void ChangeShip(ShipDataScript newData)
    {
        if(currentShip) { WriteTelemetry(); }
        tel.deaths = 0;
        currentShip = newData;
        dragForce = currentShip.GetMaxAccel() / currentShip.GetMaxVel();
        dragForceRot = currentShip.GetMaxRotAccel() / currentShip.GetMaxRotVel();
        transform.localScale = Vector3.one * currentShip.GetScale();
        maxHealth = currentShip.GetHealth();
        GetComponent<SpriteRenderer>().sprite = currentShip.GetSprite();
        ResetShip();
    }

    public void ResetShip()
    {
        //Reset Physics
        currentLinAccel = 0.0f;
        GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
        transform.position = Vector3.zero;
        currentRotAccel = 0.0f;
        GetComponent<Rigidbody>().angularVelocity = Vector3.zero;
        transform.rotation = Quaternion.Euler(0.0f, 0.0f, 0.0f);

        damageEmittor.rateOverTime = 0.0f;
        currentHealth = maxHealth;
        currentSubHealth = maxHealth;
        mainHealthBar.GetComponent<BarFill>().FillPercent(1.0f);
        subHealthBar.GetComponent<BarFill>().FillPercent(1.0f);

        //Reset telemetry data
        tel.lastPosition = Vector3.zero;
        tel.distance = 0.0f;
        tel.totalTime = 0.0f;
        tel.timer = 0.0f;
        tel.healthLost = 0.0f;
        tel.data = "TIME, DISTANCE, POSITION, ROTATION, LIN VEL (mag), ROT VEL, LIN ACCEL, ROT ACCEL, SHOTS, MISSILES, HEALTH, DAMAGE, BASIC KILLS, DEATHS \n"; ;
    }

    public float GetHealth()
    {
        return currentHealth;
    }

    public float GetMaxHealth()
    {
        return maxHealth;
    }

    public Vector3 GetPosition()
    {
        return transform.position;
    }

    public float GetMaxVelocity()
    {
        return currentShip.GetMaxVel();
    }

    public void IncreaseBasicKills(int amount)
    {
        tel.kills += amount;
    }

    public void ToggleAutoPilot()
    {
        autopilot = !autopilot;
        automaticPilot.throtTimer = 0.0f;
        automaticPilot.rotTimer = 0.0f;
    }

    private void OnCollisionEnter(Collision collision)
    {
        Enemy enemy = collision.gameObject.GetComponent<Enemy>();
        if (enemy)
        {
            TakeDamage(enemy.GetTouchDamage());
            Vector3 hitPoint = collision.GetContact(0).point;
            //Project current velocity onto hit direction
            hitPoint = transform.position - hitPoint;
            Vector3 projection = Vector3.Project(rb.linearVelocity, hitPoint);
            //Calculate the force
            float totalForce = ((projection.magnitude * 1.0f / Time.fixedDeltaTime) + (collision.impulse.magnitude / Time.fixedDeltaTime));
            float maxForce = currentShip.GetMaxVel() / Time.fixedDeltaTime;
            if (totalForce > maxForce) { totalForce = maxForce; }
            //Add the force
            rb.AddForce(hitPoint.normalized * totalForce);
        }
        else if (collision.gameObject.GetComponent<Bullet>())
        {
            TakeDamage(1.0f);
        }
        trailEmittor.Play();
        damageTimer = 0.25f;
    }

    private void OnCollisionStay(Collision collision)
    {
        if(damageTimer <= 0.0f)
        {
            Enemy enemy = collision.gameObject.GetComponent<Enemy>();
            if (enemy)
            {
                TakeDamage(enemy.GetTouchDamage());
                Vector3 hitPoint = collision.GetContact(0).point;
                //Project current velocity onto hit direction
                hitPoint = transform.position - hitPoint;
                Vector3 projection = Vector3.Project(rb.linearVelocity, hitPoint);
                //Calculate the force
                float totalForce = ((projection.magnitude * 1.0f / Time.fixedDeltaTime) + (collision.impulse.magnitude / Time.fixedDeltaTime));
                float maxForce = currentShip.GetMaxVel() / Time.fixedDeltaTime;
                if (totalForce > maxForce) { totalForce = maxForce; }
                //Add the force
                rb.AddForce(hitPoint.normalized * totalForce);
            }
            else if (collision.gameObject.GetComponent<Bullet>())
            {
                TakeDamage(1.0f);
            }
            trailEmittor.Play();
            damageTimer = 0.25f;
        }
    }

    public void WriteTelemetry()
    {
        StreamWriter stream = new StreamWriter(tel.file, false);
        stream.Write(currentShip.GetName() + "\n");
        stream.Write(tel.data);
        stream.Close();
    }

    private void OnApplicationQuit()
    {
        WriteTelemetry();
    }


    private void UpdateControlStates()
    {
        automaticPilot.throtTimer -= Time.deltaTime;
        automaticPilot.rotTimer -= Time.deltaTime;
        automaticPilot.missileTimer -= Time.deltaTime;
        automaticPilot.gunTimer -= Time.deltaTime;

        //Throttle
        if(automaticPilot.throtTimer <= 0.0f)
        {
            float picker = Random.Range(0, 1.0f);
            float sum = 0.0f;
            for(int i = 0; i < automaticPilot.throtStateRates.Length; ++i)
            {
                sum += automaticPilot.throtStateRates[i];
                if(picker < sum)
                {
                    automaticPilot.throttle = (AutomaticPilot.ThrottleState)i;
                    break;
                }
            }
            //Set New Table Base On New State
            switch (automaticPilot.throttle)
            {
                case AutomaticPilot.ThrottleState.Idle:
                    automaticPilot.throtDurMin = 1.0f;
                    automaticPilot.throtDurMax = 2.0f;
                    automaticPilot.throtStateRates = new float[3] { 0.1f, 0.5f, 0.4f };
                    break;
                case AutomaticPilot.ThrottleState.Accelerate:
                    automaticPilot.throtDurMin = 2.0f;
                    automaticPilot.throtDurMax = 4.0f;
                    automaticPilot.throtStateRates = new float[3] { 0.8f, 0.2f, 0.0f };
                    break;
                case AutomaticPilot.ThrottleState.Decelerate:
                    automaticPilot.throtDurMin = 2.0f;
                    automaticPilot.throtDurMax = 3.0f;
                    automaticPilot.throtStateRates = new float[3] { 0.45f, 0.55f, 0.0f };
                    break;
            }
            automaticPilot.throtTimer = Random.Range(automaticPilot.throtDurMin, automaticPilot.throtDurMax);
        }

        //Rotator
        if(automaticPilot.rotTimer <= 0.0f)
        {
            BossEnemy boss = FindFirstObjectByType<BossEnemy>();
            if(boss)
            {
                //Get Angle to Boss
                Vector3 toBoss = boss.transform.position - transform.position;
                float angleTo = Vector3.Angle(transform.up, toBoss);
                //If kinda facing 
                if(angleTo < 20.0f)
                {
                    automaticPilot.rotator = AutomaticPilot.DirectionState.None;
                }
                else
                {
                    angleTo = angleTo * Mathf.Sign(Vector3.Cross(transform.up, toBoss).z);
                    if(angleTo < 0.0f)
                    {
                        automaticPilot.rotator = AutomaticPilot.DirectionState.Right;
                    }
                    else
                    {
                        automaticPilot.rotator = AutomaticPilot.DirectionState.Left;
                    }
                }

            }
            else
            {
                float picker = Random.Range(0, 1.0f);
                float sum = 0.0f;
                for (int i = 0; i < automaticPilot.rotStateRates.Length; ++i)
                {
                    sum += automaticPilot.rotStateRates[i];
                    if (picker < sum)
                    {
                        automaticPilot.rotator = (AutomaticPilot.DirectionState)i;
                        break;
                    }
                }
            }
            //Set New Table Base On New State
            switch (automaticPilot.rotator)
            {
                case AutomaticPilot.DirectionState.None:
                    automaticPilot.rotDurMin = 1.0f;
                    automaticPilot.rotDurMax = 3.0f;
                    automaticPilot.rotStateRates = new float[3] { 0.5f, 0.25f, 0.25f };
                    break;
                case AutomaticPilot.DirectionState.Left:
                    automaticPilot.rotDurMin = 0.5f;
                    automaticPilot.rotDurMax = 0.75f;
                    automaticPilot.rotStateRates = new float[3]{ 0.8f, 0.0f, 0.2f};
                    break;
                case AutomaticPilot.DirectionState.Right:
                    automaticPilot.rotDurMin = 0.5f;
                    automaticPilot.rotDurMax = 0.75f;
                    automaticPilot.rotStateRates = new float[3] { 0.8f, 0.2f, 0.0f };
                    break;
            }
            automaticPilot.rotTimer = Random.Range(automaticPilot.rotDurMin, automaticPilot.rotDurMax);
        }

        //Chaingun
        if (automaticPilot.gunTimer <= 0.0f)
        {
            float picker = Random.Range(0, 1.0f);
            float sum = 0.0f;
            for (int i = 0; i < automaticPilot.chaingunStateRates.Length; ++i)
            {
                sum += automaticPilot.chaingunStateRates[i];
                if (picker < sum)
                {
                    automaticPilot.chaingun = (AutomaticPilot.ChaingunState)i;
                    break;
                }
            }
            //Set New Table Base On New State
            switch (automaticPilot.chaingun)
            {
                case AutomaticPilot.ChaingunState.Idle:
                    gun.SetAutoFire(false);
                    automaticPilot.gunDurMin = 1.0f;
                    automaticPilot.gunDurMax = 2.0f;
                    automaticPilot.chaingunStateRates = new float[2] { 0.3f, 0.7f };
                    break;
                case AutomaticPilot.ChaingunState.Fire:
                    gun.SetAutoFire(true);
                    automaticPilot.gunDurMin = 3.0f;
                    automaticPilot.gunDurMax = 5.0f;
                    automaticPilot.chaingunStateRates = new float[2] { 0.3f, 0.7f };
                    break;
            }
            automaticPilot.gunTimer = Random.Range(automaticPilot.gunDurMin, automaticPilot.gunDurMax);
        }


        //Missile launcher
        if (automaticPilot.missileTimer <= 0.0f)
        {
            automaticPilot.missileTimer = automaticPilot.missileDur;
            if(Random.Range(0.0f, 1.0f) > 0.5f)
            {
                launcher.AutoCallsLaunch();
            }
        }
    }
}
