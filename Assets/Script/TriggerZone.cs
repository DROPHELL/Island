using UnityEngine;
using TMPro;

public class TriggerZone : MonoBehaviour
{
    public AudioClip lockedSound;
    public TextMeshProUGUI textHints;
    public Light doorLight;             
    public DoorManager door;            

    void OnTriggerEnter(Collider col)
    {
        if (!col.gameObject.CompareTag("Player"))
            return;

        Debug.Log("Aktualny poziom energii: " + Inventory.charge);

        if (Inventory.charge == 4)
        {
            if (door != null)
                door.DoorCheck();

            
            GameObject hud = GameObject.Find("PowerGUI");
            if (hud != null)
                Destroy(hud);

           
            if (doorLight != null)
                doorLight.color = Color.green;

            Debug.Log("Drzwi otwarte! Zebrano komplet ogniw.");
        }

     
        else if (Inventory.charge > 0)
        {
            if (textHints != null)
                textHints.SendMessage("ShowHint", "Drzwi ani drgną… \n pewnie potrzebują więcej mocy...");

            if (lockedSound != null)
                GetComponent<AudioSource>().PlayOneShot(lockedSound);
        }

        else
        {
            if (textHints != null)
                textHints.SendMessage("ShowHint", "Te drzwi wyglądają na zamknięte... \n potrzebuję zasilać generator!");

            col.gameObject.SendMessage("HUDon", SendMessageOptions.DontRequireReceiver);

            if (lockedSound != null)
                GetComponent<AudioSource>().PlayOneShot(lockedSound);
        }
    }
}
