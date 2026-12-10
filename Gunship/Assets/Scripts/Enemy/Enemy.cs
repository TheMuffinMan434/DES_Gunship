using System.IO;
using UnityEngine;
using UnityEngine.Rendering;
using static Main;

public class Enemy : MonoBehaviour
{
    public enum EnemyType { Invalid = -1, Basic, Boss, Fist, Healer, Gun, Missile};

    public Color hurtColor = Color.red;
    public string enemyName;
    public float maxHealth = 5;
    private float health = 5;
    public float touchDamage = 1.0f;

    [HideInInspector]
    public EnemyType type = EnemyType.Invalid;
    [HideInInspector]
    public Rigidbody rb;
    [HideInInspector]
    public GameObject target;

    public virtual void Awake()
    {
        rb = GetComponent<Rigidbody>();
        target = GameObject.Find("Ship");
        health = maxHealth;
    }

    public virtual void Update() { }

    public virtual void FixedUpdate() { }

    public EnemyType GetEnemyType() { return type; }

    public float GetMaxHealth() { return maxHealth;  }
    public float GetHealth() { return health; }
    public void SetHealth(float newHealth) { health = newHealth; }
    public float GetTouchDamage() { return touchDamage; }

    public virtual void TakeDamage(float damage)
    {
        health -= damage;
        AddActionToList(new ChangeColorAction(0.0f, 0.5f, hurtColor, Color.white, gameObject, Actions.Ease.Ease_In_Sqr, false));
        if(health <= 0.0f)
        {
            GetDestroyedBozo();
        }
    }

    public virtual void GetDestroyedBozo() { Destroy(gameObject); }

    public virtual void WriteTelemetry(string data)
    {
        StreamWriter stream = new StreamWriter(enemyName + "Data.csv", false);
        stream.WriteLine(data);
        stream.Close();
    }
}
