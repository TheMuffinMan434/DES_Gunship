using UnityEngine;

[CreateAssetMenu(fileName = "ChaingunData", menuName = "Scriptable Objects/ChaingunData")]
public class ChaingunData : ScriptableObject
{
    [SerializeField]
    private float maxFireRate;
    [SerializeField]
    private float incRate;
    [SerializeField]
    private float decRate;
    [SerializeField]
    private float maxSpread;
    [SerializeField]
    private float bulletForce;
    [SerializeField]
    private float bulletLife;

    public float GetMaxFireRate() { return maxFireRate; }
    public float GetIncRate() {  return incRate; }
    public float GetDecRate() { return decRate; }
    public float GetMaxSpread() { return maxSpread; }
    public float GetBulletForce() { return bulletForce; }
    public float GetBulletLife() { return bulletLife; }
}
