using UnityEngine;
using UnityEngine.Rendering;

public class BarFill : MonoBehaviour
{
    private Vector3 initPos;
    private float initScale;

    private void Awake()
    {
        initPos = transform.localPosition;
        initScale = transform.localScale.x;
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    public void FillPercent(float percent)
    {
        transform.localScale = new Vector3(initScale * percent, transform.localScale.y, transform.localScale.z);
        transform.localPosition = new Vector3(initPos.x + (transform.localScale.x - initScale) / 2.0f, initPos.y, initPos.z);
    }
}
