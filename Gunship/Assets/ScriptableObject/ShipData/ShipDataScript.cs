using UnityEngine;

[CreateAssetMenu(fileName = "ShipDataScript", menuName = "Scriptable Objects/ShipDataScript")]
public class ShipDataScript : ScriptableObject
{
    //Linear
    [SerializeField]
    private float MaxVel;
    [SerializeField]
    private float MaxAccel;
    [SerializeField]
    private float Jerk;
    //Rotational
    [SerializeField]
    private float RotationalMaxVel;
    [SerializeField]
    private float RotationalMaxAccel;
    [SerializeField]
    private float RotationalJerk;
    //Basic Ship Data
    [SerializeField]
    private float Health;
    [SerializeField]
    private float RecoveryRate;
    [SerializeField]
    private float ManeuverabilityLoss;
    [SerializeField]
    private Sprite Sprite;
    [SerializeField]
    private float Scale;
    [SerializeField]
    private string Name;


    public float GetMaxVel() { return MaxVel; }
    public float GetMaxAccel() { return MaxAccel; }
    public float GetJerk() { return Jerk; }


    public float GetMaxRotVel() { return RotationalMaxVel; }
    public float GetMaxRotAccel() { return RotationalMaxAccel; }
    public float GetRotationalJerk() { return  RotationalJerk; }


    public float GetHealth() { return Health; }
    public float GetRecoveryRate() { return RecoveryRate; }
    public float GetManeuverabilityLoss() { return ManeuverabilityLoss; }
    public Sprite GetSprite() { return Sprite; }
    public float GetScale() { return Scale; }
    public string GetName() { return Name; }
}
