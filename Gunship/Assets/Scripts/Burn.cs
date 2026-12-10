using UnityEngine;

public class Burn : MonoBehaviour
{
    [SerializeField]
    private float dotCooldown;
    [SerializeField]
    private float dotDamage;

    private GameObject parent;
    private float damageTimer;
    private void Awake()
    {
        parent = transform.parent.gameObject;
        damageTimer = dotCooldown;
        DamageParent(1.0f);

        Burn[] otherBurns = parent.GetComponentsInChildren<Burn>();
        if(otherBurns.Length > 1)
        {
            foreach(Burn b in otherBurns)
            {
                if(b != this)
                {
                    b.gameObject.GetComponent<LifeTime>().SetLifeTime(gameObject.GetComponent<LifeTime>().GetLifeTime());
                }
            }
            Destroy(gameObject);
        }
    }

    // Update is called once per frame
    void Update()
    {
        damageTimer -= Time.deltaTime;
        if(damageTimer <= 0.0f)
        {
            DamageParent(dotDamage);
            damageTimer = dotCooldown;
        }

    }

    private void DamageParent(float damageAmount)
    {
        ShipScript player = parent.GetComponent<ShipScript>();
        if(player)
        {
            player.TakeDamage(damageAmount);
            return;
        }
        BasicEnemy enemy = parent.GetComponent<BasicEnemy>();
        if(enemy)
        {
            enemy.TakeDamage(damageAmount);
            return;
        }
    }
}
