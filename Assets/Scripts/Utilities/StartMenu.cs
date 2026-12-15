using UnityEngine;
using TMPro;

public class StartMenu : MonoBehaviour
{
    public TextMeshProUGUI startText;

    private float alpha = 0.0f;

    public float flashSpeed = 1.0f;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (startText == null)
        {
            enabled = false;
            return;
        }
    }

    // Update is called once per frame
    void Update()
    {
        float sinValue = Mathf.Sin(Time.time * flashSpeed);

        alpha = (sinValue + 1.0f) * 0.5f;


        Color currentColor = startText.color;

        currentColor.a = alpha;

        startText.color = currentColor;
    }
}