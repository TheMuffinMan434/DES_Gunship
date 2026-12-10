using System.Data;
using UnityEngine;
using System.Collections.Generic;
using System.Xml;
using Unity.VisualScripting;

public class DeathWave : MonoBehaviour
{
    [SerializeField]
    private float durration;
    [SerializeField]
    private float maxRadius;


    private float currentRad;
    private float timer;

    List<GameObject> inHitZone;
    private void Awake()
    {
        LifeTime lifeTime = gameObject.AddComponent<LifeTime>();
        lifeTime.SetLifeTime(durration);

        ParticleSystem.MainModule particleSys = gameObject.GetComponent<ParticleSystem>().main;
        particleSys.startLifetime = durration;
        particleSys.startSpeed = maxRadius / durration;

        inHitZone = new List<GameObject>();

        timer = 0.0f;
        currentRad = 0.0f;
    }

    void Update()
    {
        timer += Time.deltaTime;
        currentRad = maxRadius * (timer / durration);

        float innerRad = currentRad - 0.3f;
        float outerRad = currentRad + 0.3f;
        BasicEnemy[] bbys = FindObjectsByType<BasicEnemy>(FindObjectsSortMode.None);
        foreach(BasicEnemy en in bbys)
        {
            Vector3 toEn = (en.transform.position - transform.position);
            float dist = toEn.magnitude;
            if (dist > innerRad && dist < outerRad)
            {
                if(!inHitZone.Contains(en.gameObject))
                {
                    en.TakeDamage(1.0f);
                    inHitZone.Add(en.gameObject);
                }
            }
            else if (inHitZone.Contains(en.gameObject))
            {
                inHitZone.Remove(en.gameObject);
            }
        }

        ShipScript player = FindFirstObjectByType<ShipScript>();
        float distance = (player.transform.position - transform.position).magnitude;
        if(distance > innerRad && distance < outerRad)
        {
            if(!inHitZone.Contains(player.gameObject))
            {
                player.TakeDamage(1.0f);
                inHitZone.Add(player.gameObject);
            }
        }
        else if (inHitZone.Contains(player.gameObject))
        {
            inHitZone.Remove(player.gameObject);
        }

        Main.DebugDrawCircle(innerRad, transform.position, Color.green, 100);
        Main.DebugDrawCircle(currentRad, transform.position, Color.red, 100);
        Main.DebugDrawCircle(outerRad, transform.position, Color.green, 100);
    }
}
