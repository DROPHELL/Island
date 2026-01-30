using UnityEngine;

public class DoorManager : MonoBehaviour
{
    public AudioClip doorOpenSound;
    public AudioClip doorShutSound;
    public float doorOpenTime = 3.0f;
    bool doorIsOpen = false;
    float doorTimer = 0.0f;

    void Door(AudioClip clip, bool openCheck, string animName)
    {
        doorIsOpen = openCheck;
        GetComponent<AudioSource>().PlayOneShot(clip);
        transform.parent.GetComponent<Animation>().Play(animName);
    }

    public void DoorCheck()
    {
        if (!doorIsOpen)
        {
            Door(doorOpenSound, true, "dooropen");
            doorTimer = Time.time + doorOpenTime;
        }
    }

    void Update()
    {
        if (doorIsOpen && Time.time > doorTimer)
        {
            Door(doorShutSound, false, "doorshut");
        }
    }
}
