using UnityEngine;
using static Main;

[RequireComponent (typeof(Camera))]
public class CameraControl : MonoBehaviour
{
    [SerializeField]
    private float minZoom;
    [SerializeField]
    private float maxZoom;

    private GameObject player;
    private GameObject parent;
    private Camera cam;

    Vector3 targetPos;
    Vector3 currentPos;

    /*private Vector3 currentPos;
    private Vector3 targetPos;*/
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        player = GameObject.Find("Ship");
        parent = transform.parent.gameObject;
        cam = GetComponent<Camera>();

        currentPos = parent.transform.position;
        targetPos = currentPos;
    }

    // Update is called once per frame
    void Update()
    {
        targetPos = player.transform.position + (player.GetComponent<Rigidbody>().linearVelocity * Time.fixedDeltaTime); //Procede the player
        targetPos.z = currentPos.z; // DON'T CHANGE THE Z_POSITION
        float percent = 0.9f;
        currentPos = currentPos + (targetPos - currentPos) * percent;
        parent.transform.position = currentPos;
        Zoom();
    }

    private void Zoom()
    {
        float percent = EasingLibrary.EaseInCube(player.GetComponent<Rigidbody>().linearVelocity.magnitude / player.GetComponent<ShipScript>().GetMaxVelocity());
        float target = minZoom + (maxZoom - minZoom) * percent;
        cam.orthographicSize += (target - cam.orthographicSize) * 0.75f;
    }

    public void Shake()
    {
        AddActionToList(new ShakeAction(0.0f, 2.0f, transform.position, transform.rotation.eulerAngles.z, 0.1f, 0.1f, 3.0f, gameObject, Actions.Ease.Linear, false));
    }
}
