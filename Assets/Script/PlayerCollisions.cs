using UnityEngine;

public class PlayerCollisions : MonoBehaviour
{
    GameObject currentDoor;

    void Update()
    {
        RaycastHit hit;
        
        if (Physics.Raycast(transform.position, transform.forward, out hit, 3))
        {
            
            if (hit.collider.gameObject.tag == "playerDoor")
            {
                currentDoor = hit.collider.gameObject;

              
                if (Inventory.charge >= 4)
                {
                    currentDoor.SendMessage("DoorCheck", SendMessageOptions.DontRequireReceiver);
                    Debug.Log("Drzwi otwarte – zebrano 4 ogniwa.");
                }
                else
                {
                    Debug.Log("Musisz zebrać wszystkie 4 ogniwa, aby otworzyć drzwi! (" + Inventory.charge + "/4)");
                }
            }
        }
    }
}
