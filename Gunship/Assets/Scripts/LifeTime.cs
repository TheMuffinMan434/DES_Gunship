using UnityEngine;

public class LifeTime : MonoBehaviour
{
    [SerializeField]
    private bool spawnParticles = false;
    [SerializeField]
    private GameObject particles;
    [SerializeField]
    private float lifeTime = 0.0f;
    private float time = 0.0f;

    void Update()
    {
        time += Time.deltaTime;
        if(time >= lifeTime)
        {
            if(spawnParticles)
            {
                Instantiate(particles, transform.position, transform.rotation);
            }
            Destroy(gameObject);
        }
    }

    public void SetLifeTime(float lifeTime)
    {
        this.lifeTime = lifeTime;
    }

    public float GetLifeTime()
    {
        return this.lifeTime;
    }
}
