using UnityEngine;
using UnityEngine.Rendering.Universal;

[CreateAssetMenu(fileName = "MissileData", menuName = "Scriptable Objects/MissileData")]
public class MissileData : ScriptableObject
{
    [SerializeField]
    private float launchCooldown;
    [SerializeField]
    private int numMissiles;
    [SerializeField]
    private float outwardDurration;
    [SerializeField]
    private float minLaunchForce;
    [SerializeField]
    private float maxLaunchForce;
    [SerializeField]
    private float missileLife;



    public float GetCooldown() { return launchCooldown; }
    public int GetNumMissiles() { return numMissiles % 2 == 0 ? numMissiles : numMissiles + 1; }
    public float GetOutwardDurration() { return outwardDurration; }
    public float GetLaunchForce() { return Random.Range(minLaunchForce, maxLaunchForce); }
    public float GetMissileLife() { return missileLife; }
}
