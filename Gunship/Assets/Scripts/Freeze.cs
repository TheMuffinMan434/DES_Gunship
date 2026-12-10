using UnityEngine;

public class Freeze : MonoBehaviour
{
    private GameObject parent;
    private void Awake()
    {
        parent = transform.parent.gameObject;
        DamageParent(1.0f);
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void DamageParent(float damageAmount)
    {
        ShipScript player = parent.GetComponent<ShipScript>();
        if (player)
        {
            player.TakeDamage(damageAmount);
            return;
        }
        BasicEnemy enemy = parent.GetComponent<BasicEnemy>();
        if (enemy)
        {
            enemy.TakeDamage(damageAmount);
            return;
        }
    }
}
