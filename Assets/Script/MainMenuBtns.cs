using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;
using UnityEngine.SceneManagement;

[RequireComponent(typeof(AudioSource))]
public class MainMenuBtns : MonoBehaviour,
IPointerEnterHandler, IPointerExitHandler,
IPointerUpHandler, IPointerDownHandler
{
    public string levelToLoad;
    public Sprite normalTexture;
    public Sprite rollOverTexture;
    public AudioClip beep;
    public bool quitButton = false;

    public void OnPointerEnter(PointerEventData e)
    {
        GetComponent<Image>().sprite = rollOverTexture;
    }

    public void OnPointerExit(PointerEventData e)
    {
        GetComponent<Image>().sprite = normalTexture;
    }

    public void OnPointerUp(PointerEventData e)
    {
        if (quitButton)
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.isPlaying = false;
#else
        Application.Quit();
#endif
        }
        else if (!string.IsNullOrEmpty(levelToLoad))
        {
            GetComponent<AudioSource>().PlayOneShot(beep);
            SceneManager.LoadScene(levelToLoad);
        }
    }


    public void OnPointerDown(PointerEventData e) { }
}
