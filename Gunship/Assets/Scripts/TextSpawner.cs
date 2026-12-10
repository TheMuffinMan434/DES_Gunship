using TMPro;
using UnityEngine;
using static Main;

public class TextSpawner : MonoBehaviour
{
    private static GameObject shipNameDisplay;
    private static GameObject spawnableText;
    private void Awake()
    {
        shipNameDisplay = GameObject.Find("ShipName");
        spawnableText = Resources.Load<GameObject>("Prefabs/TextBox");
    }

    public static void ShipChange(string shipName)
    {
        TextMeshProUGUI tmp = shipNameDisplay.GetComponent<TextMeshProUGUI>();
        tmp.text = "The " + shipName;
        tmp.color = new Color(tmp.color.r, tmp.color.g, tmp.color.b, 1.0f);
        AddActionToList(new FadeTextAction(1.5f, 1.0f, 1.0f, 0.0f, tmp, Actions.Ease.Linear, false));
    }

    public static void InfoText(string text, Vector3 position, float fadeDurration, Vector3 force)
    {
        GameObject newText = Instantiate(spawnableText, position, Quaternion.identity);
        newText.GetComponent<Rigidbody>().AddForce(force);
        TextMeshProUGUI textComp = newText.GetComponentInChildren<TextMeshProUGUI>();
        textComp.text = text;
        AddActionToList(new FadeTextAction(0.2f, fadeDurration, 1.0f, 0.0f, textComp, Actions.Ease.Ease_In_Sqr, false));
        AddActionToList(new CallbackAction<GameObject>(0.2f + fadeDurration, Destroy, newText, false));
    }
}
