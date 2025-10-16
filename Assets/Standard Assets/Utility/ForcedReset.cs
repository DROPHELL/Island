using UnityEngine;
using UnityEngine.SceneManagement;

public class ForcedReset : MonoBehaviour
{
    void Update()
    {
        // якщо натиснута клав≥ша R Ч перезапускаЇмо сцену
        if (Input.GetKeyDown(KeyCode.R))
        {
            SceneManager.LoadScene(SceneManager.GetActiveScene().name);
        }
    }
}