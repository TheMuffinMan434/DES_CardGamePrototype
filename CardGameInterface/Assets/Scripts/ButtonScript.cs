using TMPro;
using UnityEngine;
using System.Collections.Generic;

public class ButtonScript : MonoBehaviour
{
    private Color baseColor = Color.white;
    private Color hoverColor = new Vector4(0.75f, 0.75f, 0.75f, 1.0f);
    private Color disabledColor = Color.grey;

    public GameObject surface;
    private System.Action callback;
    private bool disabled;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(callback == null)
        {
            SetDisabled();
        }
    }

    // Update is called once per frame
    void Update()
    {
    }

    public void SetText(string newText)
    {
        GetComponentInChildren<TextMeshProUGUI>(true).text = newText;
    }

    public string GetText()
    {
        return GetComponentInChildren<TextMeshProUGUI>(true).text;
    }

    public void SetCallback(System.Action newCallback)
    {
        callback = newCallback;
        SetEnabled();
    }

    public void EnterHover()
    {
        surface.GetComponent<SpriteRenderer>().color = hoverColor;
    }

    public void ExitHover()
    {
        surface.GetComponent<SpriteRenderer>().color = baseColor;
    }

    public void SetDisabled()
    {
        surface.GetComponent<SpriteRenderer>().color = disabledColor;
        disabled = true;
    }

    public void SetEnabled()
    {
        surface.GetComponent<SpriteRenderer>().color = baseColor;
        disabled = false;
    }

    public bool GetDisabled()
    {
        return disabled;
    }

    public void ActivateCallback()
    {
        callback();
    }
}
