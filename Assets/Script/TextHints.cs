using UnityEngine;
using TMPro;

public class TextHints : MonoBehaviour
{
    private TextMeshProUGUI guiText;
    float timer = 0.0f;

    void Awake()
    {
        guiText = GetComponent<TextMeshProUGUI>();
        guiText.enabled = false;
    }

    public void ShowHint(string message)   
    {
        guiText.text = message;

        if (!guiText.enabled)
            guiText.enabled = true;

        timer = 0.0f;
    }

    void Update()
    {
        if (guiText.enabled)
        {
            timer += Time.deltaTime;

            if (timer >= 4f)
            {
                guiText.enabled = false;
                timer = 0.0f;
            }
        }
    }
}
