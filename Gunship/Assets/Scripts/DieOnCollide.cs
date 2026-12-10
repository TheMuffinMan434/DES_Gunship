using UnityEngine;

[RequireComponent(typeof(Collider))]
public class DieOnCollide : MonoBehaviour
{
    [SerializeField]
    private bool spawnParticles;
    [SerializeField]
    private GameObject particles;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnCollisionEnter(Collision collision)
    {
        if(spawnParticles)
        {
            Instantiate(particles, transform.position, transform.rotation);
        }
        Destroy(gameObject);
    }
}
