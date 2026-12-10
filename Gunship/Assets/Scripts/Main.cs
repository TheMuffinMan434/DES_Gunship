using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using TMPro;
using System.Linq;
using System.IO;

public class Main : MonoBehaviour
{
    [SerializeField]
    private ShipDataScript smallShip;
    [SerializeField]
    private ShipDataScript mediumShip;
    [SerializeField]
    private ShipDataScript largeShip;

    [SerializeField]
    private ChaingunData smallGun;
    [SerializeField]
    private ChaingunData medGun;
    [SerializeField]
    private ChaingunData largeGun;

    [SerializeField]
    private MissileData smallLauncher;
    [SerializeField]
    private MissileData medLauncher;
    [SerializeField]
    private MissileData largeLauncher;

    public struct PerformanceData
    {
        public PerformanceData(float interval, int maxRolling)
        {
            this.maxRolling = maxRolling;
            this.interval = interval;
            intervalCount = 0;
            timer = 0.0f;
            telemetryData = "INTERVAL, MEAN, MEDIAN, WORST \n";
            rollingTimes = new List<float>();
            intervalTimes = new List<float>();
        }

        public override string ToString()
        {
            List<float> temp = new List<float>(rollingTimes);
            float mean = temp.Count / temp.Sum();
            temp.Sort();
            return "Mean: " + mean.ToString("F3") + " Median: " + Mathf.Sqrt((1.0f / temp[temp.Count / 2]) * mean).ToString("F3") + " Worst: " + Mathf.Sqrt((1.0f / temp[temp.Count - 1]) * mean).ToString("F3");
        }

        public void UpdateData(float dt)
        {
            timer += dt;
            intervalTimes.Add(dt);
            rollingTimes.Add(dt);
            if(rollingTimes.Count > maxRolling) { rollingTimes.RemoveAt(0); }
            if(timer >= interval)
            {
                timer = 0.0f;
                intervalTimes.Sort();
                float mean = intervalTimes.Count / intervalTimes.Sum();
                telemetryData += interval * intervalCount + " - " + interval * (++intervalCount) + "s ," +
                                 mean.ToString("F3") + "," +
                                 Mathf.Sqrt((1.0f / intervalTimes[intervalTimes.Count / 2]) * mean).ToString("F3") + "," +
                                 Mathf.Sqrt((1.0f / intervalTimes[intervalTimes.Count - 1]) * mean).ToString("F3") + "\n";
                intervalTimes.Clear();
            }
        }

        public void WriteToFile()
        {
            StreamWriter stream = new StreamWriter("PerformanceData.csv", false);
            stream.WriteLine(telemetryData);
            stream.Close();
        }

        int maxRolling, intervalCount;
        float interval, timer;
        string telemetryData;

        List<float> rollingTimes;
        List<float> intervalTimes;
    }
    private PerformanceData performaceTracker;

    private static GameObject player;
    private static GameObject chaingun;
    private static GameObject missile;
    private GameObject enemySpawner;

    private ShipDataScript currentShipData;
    private ChaingunData currentChaingunData;
    private MissileData currentMissileData;
    private CameraControl cam;
    private static Image veil;
    private TextMeshProUGUI performance;

    private static ActionList actionList;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        //Initialize constatnt data
        actionList = new ActionList();
        performaceTracker = new PerformanceData(10.0f, 3000);
        player = GameObject.Find("Ship");
        chaingun = GameObject.Find("Chaingun");
        missile = GameObject.Find("MissileLauncher");
        enemySpawner = GameObject.Find("EnemySpawner");
        cam = GameObject.Find("CameraHolder").GetComponentInChildren<CameraControl>();
        veil = GameObject.Find("Veil").GetComponent<Image>();
        performance = GameObject.Find("PerformanceDisplay").GetComponent<TextMeshProUGUI>();

        //Set starting state
        SetShipData(smallShip, smallGun, smallLauncher);
        actionList.AddAction(new FadeImageAction(0.0f, 2.0f, 1.0f, 0.0f, veil, Actions.Ease.Ease_In_Cube, false));
        TextSpawner.ShipChange(smallShip.GetName());
        actionList.AddAction(new CallbackAction<bool>(2.0f, enemySpawner.GetComponent<EnemySpawner>().SetActive, true, false));
    }

    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Escape))
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#endif
            Application.Quit();
        }

        actionList.Update(Time.deltaTime);

        if (Input.GetKeyDown(KeyCode.R))
        {
            Restart();
        }

        if(Input.GetKeyDown(KeyCode.T))
        {
            player.GetComponent<ShipScript>().ToggleAutoPilot();
        }

        if(Input.GetKeyDown(KeyCode.Alpha1))
        {
            SwitchShipEvent(smallShip, smallGun, smallLauncher);
        }
        if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            SwitchShipEvent(mediumShip, medGun, medLauncher);
        }
        if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            SwitchShipEvent(largeShip, largeGun, largeLauncher);
        }

        //Update the performace tracker
        performaceTracker.UpdateData(Time.unscaledDeltaTime);
        performance.text = performaceTracker.ToString();
    }

    private void SwitchShipEvent(ShipDataScript newShip, ChaingunData newGun, MissileData newLauncher)
    {
        actionList.AddAction(new FadeImageAction(0.0f, 1.0f, 1.0f, veil, Actions.Ease.Ease_Out_Cube, false));

        actionList.AddAction(new CallbackAction<ShipDataScript, ChaingunData, MissileData>(1.0f, SetShipData, newShip, newGun, newLauncher, false));
        actionList.AddAction(new CallbackAction<string>(1.0f, TextSpawner.ShipChange, newShip.GetName(), false));

        actionList.AddAction(new CallbackAction(1.0f, enemySpawner.GetComponent<EnemySpawner>().ClearEnemies, false));
        actionList.AddAction(new CallbackAction(1.0f, DestroyAllProjectiles, false));

        actionList.AddAction(new FadeImageAction(1.1f, 1.0f, 1.0f, 0.0f, veil, Actions.Ease.Ease_In_Cube, false));

        actionList.AddAction(new CallbackAction<bool>(2.0f, enemySpawner.GetComponent<EnemySpawner>().SetActive, true, false));
    }

    private void SetShipData(ShipDataScript newShip, ChaingunData newGun, MissileData newLauncher)
    {
        currentShipData = newShip;
        currentChaingunData = newGun;
        currentMissileData = newLauncher;
        player.GetComponent<ShipScript>().ChangeShip(currentShipData);
        chaingun.GetComponent<Chaingun>().SetGunData(currentChaingunData);
        missile.GetComponent<MissileLauncher>().SetMissileData(currentMissileData);
    }

    private void Restart()
    {
        Time.timeScale = 1.0f;
        actionList.AddAction(new FadeImageAction(0.0f, 1.0f, 1.0f, veil, Actions.Ease.Ease_Out_Cube, false));

        actionList.AddAction(new CallbackAction(1.0f, player.GetComponent<ShipScript>().ResetShip, false));
        actionList.AddAction(new CallbackAction(1.0f, chaingun.GetComponent<Chaingun>().ResetChaingun, false));
        actionList.AddAction(new CallbackAction(1.0f, missile.GetComponent<MissileLauncher>().ResetLauncher, false));

        actionList.AddAction(new CallbackAction(1.0f, enemySpawner.GetComponent<EnemySpawner>().ClearEnemies, false));
        actionList.AddAction(new CallbackAction(1.0f, DestroyAllProjectiles, false));

        actionList.AddAction(new FadeImageAction(1.1f, 1.0f, 1.0f, 0.0f, veil, Actions.Ease.Ease_In_Cube, false));

        actionList.AddAction(new CallbackAction<bool>(2.0f, enemySpawner.GetComponent<EnemySpawner>().SetActive, true, false));
    }

    public static void DestroyAllProjectiles()
    {
        Missile[] missiles = FindObjectsByType<Missile>(FindObjectsSortMode.None);
        foreach(Missile missile in missiles)
        {
            Destroy(missile.gameObject);
        }
        Bullet[] bullets = FindObjectsByType<Bullet>(FindObjectsSortMode.None);
        foreach(Bullet bullet in bullets)
        {
            Destroy(bullet.gameObject);
        }
    }

    public static void PlayerDeathSequence()
    {
        actionList.AddAction(new FadeImageAction(0.0f, 3.0f, 1.0f, veil, Actions.Ease.Ease_Out_Sqr, false));

        actionList.AddAction(new CallbackAction(3.0f, player.GetComponent<ShipScript>().ResetShip, false));
        actionList.AddAction(new CallbackAction(3.0f, chaingun.GetComponent<Chaingun>().ResetChaingun, false));
        actionList.AddAction(new CallbackAction(3.0f, missile.GetComponent<MissileLauncher>().ResetLauncher, false));

        actionList.AddAction(new CallbackAction(3.0f, DestroyAllProjectiles, false));

        actionList.AddAction(new FadeImageAction(3.1f, 1.0f, 1.0f, 0.0f, veil, Actions.Ease.Ease_In_Cube, false));
    }

    public static void AddActionToList(Actions action)
    {
        actionList.AddAction(action);
    }


    public static void DebugDrawCircle(float radius, Vector3 center, Color color, int segments)
    {
#if UNITY_EDITOR
        float angleDif = 360.0f / segments;
        for(int i = 0; i < segments; ++i)
        {
            Vector3 start = center + new Vector3(Mathf.Cos(angleDif * i * Mathf.Deg2Rad) * radius, Mathf.Sin(angleDif * i * Mathf.Deg2Rad) * radius, 0.0f);
            Vector3 end = center + new Vector3(Mathf.Cos(angleDif * (i + 1) * Mathf.Deg2Rad) * radius, Mathf.Sin(angleDif * (i + 1) * Mathf.Deg2Rad) * radius, 0.0f);
            Debug.DrawLine(start, end, color);
        }
#endif
    }

    private void OnApplicationQuit()
    {
        performaceTracker.WriteToFile();
    }
}
