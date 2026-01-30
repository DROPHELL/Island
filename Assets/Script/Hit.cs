using UnityEngine;

public class Hit : MonoBehaviour
{
    void OnCollisionEnter(Collision col)
    {
        if (col.gameObject.name == "coconut")
        {
            GetComponent<Animator>().SetTrigger("hit");
        }
    }
}
