using UnityEngine;
using UnityEngine.SceneManagement;
using System.Collections;

[RequireComponent(typeof(AudioSource))]
public class MainMenuGUI : MonoBehaviour
{
    public AudioClip beep;
    public GUISkin menuSkin;
    public Rect menuArea;
    public Texture gameLogo;

    public bool adjustPosition;
    public bool adjustSize;

    Rect playBtnRect;
    Rect instructionsBtnRect;
    Rect quitBtnRect;
    public Rect instructionsRect;

    float buttonWidth = 200f;
    float buttonHeight = 40f;
    float space = 20f;

    float coefX = 1f;
    float coefY = 1f;

    string menuPage = "main";

    void Start()
    {
        if (adjustSize)
        {
            coefX = Screen.width / 1024f;
            coefY = Screen.height / 768f;

            menuArea.width *= coefX;
            menuArea.height *= coefY;
        }

        if (adjustPosition)
        {
            float w2 = menuArea.width * 0.5f;
            float h2 = menuArea.height * 0.5f;

            menuArea.x = (menuArea.x + w2) * Screen.width / 1024f - w2;
            menuArea.y = (menuArea.y + h2) * Screen.height / 768f - h2;
        }

        playBtnRect = new Rect(50 * coefX, 250 * coefY, buttonWidth * coefX, buttonHeight * coefY);
        instructionsBtnRect = new Rect(
            50 * coefX,
            (250 + buttonHeight + space) * coefY,
            buttonWidth * coefX,
            buttonHeight * coefY
        );
        quitBtnRect = new Rect(
            50 * coefX,
            (250 + (buttonHeight + space) * 2) * coefY,
            buttonWidth * coefX,
            buttonHeight * coefY
        );

        instructionsRect = new Rect(
            0,
            250 * coefY,
            300 * coefX,
            buttonHeight * 3 * coefY
        );
    }

    void OnGUI()
    {
        GUI.skin = menuSkin;

        GUI.BeginGroup(menuArea);

        GUI.DrawTexture(new Rect(0, 0, 300 * coefX, 211 * coefY), gameLogo);

        if (menuPage == "main")
        {
            if (GUI.Button(playBtnRect, "Play"))
            {
                StartCoroutine(ButtonAction("SampleScene"));
            }

            if (GUI.Button(instructionsBtnRect, "Instructions"))
            {
                GetComponent<AudioSource>().PlayOneShot(beep);
                menuPage = "instructions";
            }

            if (GUI.Button(quitBtnRect, "Quit"))
            {
                StartCoroutine(ButtonAction("quit"));
            }
        }
        else if (menuPage == "instructions")
        {
            GUI.Label(
                instructionsRect,
                "Obudziłeś się na tajemniczej wyspie...\nZnajdź sposób na zwrócenie na siebie uwagi,\ninaczej zostaniesz tu na zawsze!"
            );

            if (GUI.Button(quitBtnRect, "Back"))
            {
                GetComponent<AudioSource>().PlayOneShot(beep);
                menuPage = "main";
            }
        }

        GUI.EndGroup();
    }

    IEnumerator ButtonAction(string level)
    {
        GetComponent<AudioSource>().PlayOneShot(beep);
        yield return new WaitForSeconds(0.35f);

        if (level != "quit")
        {
            SceneManager.LoadScene(level);
        }
        else
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
            Application.Quit();
#endif
        }
    }
}
