using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class Inventory : MonoBehaviour
{

    public static int charge = 0;
    public AudioClip collectSound;

    public Texture2D[] hudCharge;
    public RawImage chargeHudGUI;

    public Texture2D[] meterCharge;
    public Renderer meter;


    public RawImage matchHudGUI;
    bool haveMatches = false;

    public TextHints textHints;   
    bool fireIsLit = false;


    void Start()
    {
        charge = 0;

        if (chargeHudGUI != null)
            chargeHudGUI.enabled = false;

        if (matchHudGUI != null)
            matchHudGUI.enabled = false;
    }


    void HUDon()
    {
        if (chargeHudGUI != null && !chargeHudGUI.enabled)
            chargeHudGUI.enabled = true;
    }

    void CellPickup()
    {
        HUDon();

        if (collectSound != null)
            AudioSource.PlayClipAtPoint(collectSound, transform.position);

        charge++;

        if (chargeHudGUI != null && hudCharge.Length > charge)
            chargeHudGUI.texture = hudCharge[charge];

        if (meter != null && meterCharge.Length > charge)
            meter.material.mainTexture = meterCharge[charge];
    }


    void MatchPickup()
    {
        Debug.Log("🔥 MatchPickup() triggered");

        haveMatches = true;

        if (collectSound != null)
            AudioSource.PlayClipAtPoint(collectSound, transform.position);

        if (matchHudGUI != null)
        {
            matchHudGUI.enabled = true;
            Debug.Log(" Match GUI enabled");
        }
        else
        {
            Debug.LogError(" matchHudGUI is NULL!");
        }
    }


    void OnControllerColliderHit(ControllerColliderHit col)
    {
        if (col.collider != null && col.collider.gameObject.name.Contains("campfire"))
        {
            Debug.Log("Player touched campfire");

            if (haveMatches)
            {
                LightFire(col.gameObject);
            }
            else if (!fireIsLit)
            {
                if (textHints != null)
                {
                    textHints.ShowHint("Mógłbym rozpalić ognisko do wezwania pomocy.\nTylko czym...");
                }
                else
                {
                    Debug.LogError("textHints is NULL!");
                }
            }
        }
    }

    void LightFire(GameObject campfire)
    {
        Debug.Log("LIGHT FIRE START");

        ParticleSystem[] fireEmitters = campfire.GetComponentsInChildren<ParticleSystem>();

        foreach (var emitter in fireEmitters)
            emitter.Play();

        campfire.GetComponent<AudioSource>().Play();

        if (matchHudGUI != null)
            matchHudGUI.enabled = false;

        haveMatches = false;
        fireIsLit = true;

        Debug.Log(" Fire lit!");
    }
}
