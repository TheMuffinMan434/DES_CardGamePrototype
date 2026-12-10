using TMPro;
using UnityEngine;

public class TextScript : MonoBehaviour
{
    private static GameObject textPref;
    private static GameObject canvas;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        textPref = Resources.Load<GameObject>("Prefabs/FadingTextPref");
        canvas = GameObject.Find("UI Canvas");
    }

    // Update is called once per frame
    void Update()
    {
    }

    public static GameObject SpawnText(string text, Color color, Vector3 position, Quaternion rotation)
    {
        GameObject t = Instantiate(textPref, position, rotation, canvas.transform);
        t.GetComponent<TextMeshProUGUI>().text = text;
        t.GetComponent<TextMeshProUGUI>().color = color;
        //t.GetComponent<TextMeshProUGUI>().alpha = 0.0f;
        return t;
    }

    //Allows for changing text in a callback
    public static void SetText(GameObject obj, string text)
    {
        obj.GetComponent<TextMeshProUGUI>().text = text;
    }
}
