using UnityEngine;

[RequireComponent(typeof(AudioSource))]
public class CoconutWin : MonoBehaviour
{
    public static int targets = 0;
    public static bool haveWon = false;

    public AudioClip winSound;
    public GameObject cellPrefab;

    void Update()
    {
        if (targets == 3 && !haveWon)
        {
            targets = 0;
            haveWon = true;

        
            GetComponent<AudioSource>().PlayOneShot(winSound);

            
            GameObject winCell = transform.Find("powerCell").gameObject;

            
            winCell.transform.Translate(-1, 0, 0);

          
            Instantiate(cellPrefab, winCell.transform.position, transform.rotation);

         
            Destroy(winCell);
        }
    }
}
